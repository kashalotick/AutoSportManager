using AutoSportManager.UnitTests.Helpers;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Services;
using Moq;

namespace AutoSportManager.UnitTests.Services;

public class StageServiceTests
{
    private readonly TestPlanData _data = new();
    private readonly Mock<IStageRepository> _stages = new();
    private readonly Mock<IChampionshipRepository> _championships = new();
    private readonly StageService _service;

    private int ChampionshipId => _data.ChampionshipA.Id;

    public StageServiceTests()
    {
        _championships.Setup(r => r.GetByIdAsync(ChampionshipId)).ReturnsAsync(_data.ChampionshipA);
        _stages.Setup(r => r.GetByIdAsync(_data.StageA.Id)).ReturnsAsync(_data.StageA);
        _service = new StageService(_stages.Object, _championships.Object);
    }

    private static StageInput Stage2(int duration = 90) =>
        new("Stage 2", "Track 2", new DateOnly(2027, 2, 20), duration);


    [Fact]
    public async Task CreateAsync_ValidData_AddsStage()
    {
        var result = await _service.CreateAsync(TestPlanData.Admin1Id, ChampionshipId, Stage2());

        Assert.True(result.Succeeded);
        _stages.Verify(r => r.AddAsync(It.Is<Stage>(s =>
            s.Name == "Stage 2" && s.NormalizedName == "STAGE 2" && s.Track == "Track 2" &&
            s.Date == new DateOnly(2027, 2, 20) && s.DurationMinutes == 90 &&
            s.ChampionshipId == ChampionshipId)), Times.Once);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(1440)]
    public async Task CreateAsync_DurationOnBoundary_Succeeds(int duration)
    {
        var result = await _service.CreateAsync(TestPlanData.Admin1Id, ChampionshipId, Stage2(duration));

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(1441)]
    public async Task CreateAsync_DurationOutOfRange_ReturnsDurationError(int duration)
    {
        var result = await _service.CreateAsync(TestPlanData.Admin1Id, ChampionshipId, Stage2(duration));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("DurationMinutes"));
        _stages.Verify(r => r.AddAsync(It.IsAny<Stage>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NameTakenInOtherCase_ReturnsNameError()
    {
        _stages.Setup(r => r.NameExistsAsync(ChampionshipId, "STAGE A", null)).ReturnsAsync(true);

        var result = await _service.CreateAsync(TestPlanData.Admin1Id, ChampionshipId, Stage2() with { Name = "stage a" });

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Name"));
        _stages.Verify(r => r.AddAsync(It.IsAny<Stage>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_DateTaken_ReturnsDateError()
    {
        // TC-6 e
        var date = new DateOnly(2027, 3, 15);
        _stages.Setup(r => r.DateExistsAsync(ChampionshipId, date, null)).ReturnsAsync(true);

        var result = await _service.CreateAsync(TestPlanData.Admin1Id, ChampionshipId, Stage2() with { Date = date });

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Date"));
        _stages.Verify(r => r.AddAsync(It.IsAny<Stage>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_EmptyNameAndTrack_ReturnsBothErrors()
    {
        var result = await _service.CreateAsync(TestPlanData.Admin1Id, ChampionshipId,
            new StageInput("", " ", new DateOnly(2027, 2, 20), 90));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.Equal(["Name", "Track"], result.Errors.Keys.Order());
    }

    [Fact]
    public async Task CreateAsync_ChampionshipOfOtherAdmin_ReturnsForbidden()
    {
        var result = await _service.CreateAsync(TestPlanData.Admin2Id, ChampionshipId, Stage2());

        Assert.Equal(ServiceStatus.Forbidden, result.Status);
        _stages.Verify(r => r.AddAsync(It.IsAny<Stage>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_UnknownChampionship_ReturnsNotFound()
    {
        var result = await _service.CreateAsync(TestPlanData.Admin1Id, 999, Stage2());

        Assert.Equal(ServiceStatus.NotFound, result.Status);
    }


    [Fact]
    public async Task UpdateAsync_KeepOwnNameAndDate_Succeeds()
    {
        var input = new StageInput("Stage A", "New track", _data.StageA.Date, 90);

        var result = await _service.UpdateAsync(TestPlanData.Admin1Id, _data.StageA.Id, input);

        Assert.True(result.Succeeded);
        Assert.Equal("New track", _data.StageA.Track);
        _stages.Verify(r => r.NameExistsAsync(ChampionshipId, "STAGE A", _data.StageA.Id), Times.Once);
        _stages.Verify(r => r.DateExistsAsync(ChampionshipId, _data.StageA.Date, _data.StageA.Id), Times.Once);
        _stages.Verify(r => r.UpdateAsync(_data.StageA), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MoveToDateOfOtherStage_ReturnsDateError()
    {
        var dateOfStageB = _data.StageB.Date;
        _stages.Setup(r => r.DateExistsAsync(ChampionshipId, dateOfStageB, _data.StageA.Id)).ReturnsAsync(true);

        var result = await _service.UpdateAsync(TestPlanData.Admin1Id, _data.StageA.Id,
            new StageInput("Stage A", "Track A", dateOfStageB, 90));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Date"));
        Assert.Equal(new DateOnly(2027, 3, 15), _data.StageA.Date);
        _stages.Verify(r => r.UpdateAsync(It.IsAny<Stage>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_StageOfOtherAdmin_ReturnsForbidden()
    {
        var result = await _service.UpdateAsync(TestPlanData.Admin2Id, _data.StageA.Id, Stage2());

        Assert.Equal(ServiceStatus.Forbidden, result.Status);
        _stages.Verify(r => r.UpdateAsync(It.IsAny<Stage>()), Times.Never);
    }


    [Fact]
    public async Task DeleteAsync_StageWithoutResults_Deletes()
    {
        _stages.Setup(r => r.HasResultsAsync(_data.StageA.Id)).ReturnsAsync(false);

        var result = await _service.DeleteAsync(TestPlanData.Admin1Id, _data.StageA.Id);

        Assert.True(result.Succeeded);
        _stages.Verify(r => r.DeleteAsync(_data.StageA), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_StageWithResults_ReturnsErrorAndKeepsStage()
    {
        _stages.Setup(r => r.HasResultsAsync(_data.StageA.Id)).ReturnsAsync(true);

        var result = await _service.DeleteAsync(TestPlanData.Admin1Id, _data.StageA.Id);

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        _stages.Verify(r => r.DeleteAsync(It.IsAny<Stage>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_StageOfOtherAdmin_ReturnsForbidden()
    {
        var result = await _service.DeleteAsync(TestPlanData.Admin2Id, _data.StageA.Id);

        Assert.Equal(ServiceStatus.Forbidden, result.Status);
        _stages.Verify(r => r.DeleteAsync(It.IsAny<Stage>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_UnknownStage_ReturnsNotFound()
    {
        var result = await _service.DeleteAsync(TestPlanData.Admin1Id, 999);

        Assert.Equal(ServiceStatus.NotFound, result.Status);
    }
}
