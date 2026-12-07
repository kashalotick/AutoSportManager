using AutoSportManager.UnitTests.Helpers;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Domain;
using AutoSportManager.Web.Services;
using Moq;

namespace AutoSportManager.UnitTests.Services;

public class ResultServiceTests
{
    private readonly TestPlanData _data = new();
    private readonly Mock<IStageRepository> _stages = new();
    private readonly Mock<IDriverRepository> _drivers = new();
    private readonly Mock<IResultRepository> _results = new();
    private readonly ResultService _service;

    private IReadOnlyList<RaceResult>? _saved;

    public ResultServiceTests()
    {
        _stages.Setup(r => r.GetByIdAsync(_data.StageA.Id)).ReturnsAsync(_data.StageA);
        _drivers.Setup(r => r.GetByChampionshipAsync(_data.ChampionshipA.Id)).ReturnsAsync(_data.Drivers);
        _results.Setup(r => r.ReplaceForStageAsync(It.IsAny<int>(), It.IsAny<IReadOnlyList<RaceResult>>()))
            .Callback<int, IReadOnlyList<RaceResult>>((_, saved) => _saved = saved)
            .Returns(Task.CompletedTask);

        _service = new ResultService(_stages.Object, _drivers.Object, _results.Object);
    }

    [Fact]
    public async Task SaveAsync_ValidResults_SavesWithPoints()
    {
        ResultEntry[] entries =
        [
            new(_data.A.Id, ResultStatus.Finished, 1, null),
            new(_data.C.Id, ResultStatus.Finished, 2, null),
            new(_data.D.Id, ResultStatus.Finished, 3, null),
            new(_data.E.Id, ResultStatus.Finished, 4, null),
            new(_data.B.Id, ResultStatus.DNF, null, null),
            new(_data.F.Id, ResultStatus.DQ, null, "  Reason A "),
        ];

        var result = await _service.SaveAsync(TestPlanData.Admin1Id, _data.StageA.Id, entries);

        Assert.True(result.Succeeded);
        Assert.NotNull(_saved);
        Assert.Equal([25, 18, 15, 12, 0, 0], _saved.Select(r => r.Points));
        Assert.All(_saved, r => Assert.Equal(_data.StageA.Id, r.StageId));
        Assert.Equal("Reason A", _saved.Single(r => r.Status == ResultStatus.DQ).DqReason);
    }

    [Fact]
    public async Task SaveAsync_ElevenFinished_PointsByTable()
    {
        var ids = Enumerable.Range(100, 11).ToList();
        _drivers.Setup(r => r.GetByChampionshipAsync(_data.ChampionshipA.Id))
            .ReturnsAsync(ids.Select(id => new Driver { Id = id }).ToList());
        var entries = ids.Select((id, i) => new ResultEntry(id, ResultStatus.Finished, i + 1, null)).ToList();

        var result = await _service.SaveAsync(TestPlanData.Admin1Id, _data.StageA.Id, entries);

        Assert.True(result.Succeeded);
        Assert.Equal([25, 18, 15, 12, 10, 8, 6, 4, 2, 1, 0], _saved!.Select(r => r.Points));
    }

    [Fact]
    public async Task SaveAsync_InvalidResults_ReturnsErrorAndSavesNothing()
    {
        ResultEntry[] entries =
        [
            new(_data.A.Id, ResultStatus.Finished, 1, null),
            new(_data.C.Id, ResultStatus.Finished, 2, null),
            new(_data.D.Id, ResultStatus.Finished, 4, null),
        ];

        var result = await _service.SaveAsync(TestPlanData.Admin1Id, _data.StageA.Id, entries);

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.Contains(ResultsValidator.BadPositions, result.Errors[""]);
        Assert.Null(_saved);
    }

    [Fact]
    public async Task SaveAsync_StageOfOtherAdmin_ReturnsForbidden()
    {
        var result = await _service.SaveAsync(TestPlanData.Admin2Id, _data.StageA.Id,
            [new(_data.A.Id, ResultStatus.Finished, 1, null)]);

        Assert.Equal(ServiceStatus.Forbidden, result.Status);
        Assert.Null(_saved);
    }

    [Fact]
    public async Task SaveAsync_UnknownStage_ReturnsNotFound()
    {
        var result = await _service.SaveAsync(TestPlanData.Admin1Id, 999, []);

        Assert.Equal(ServiceStatus.NotFound, result.Status);
        Assert.Null(_saved);
    }

    [Fact]
    public async Task GetForStageAsync_ReturnsFinishedByPositionThenDnf()
    {
        // Stage B: C 1, D 2, B 3, E 4, then A (DNF); the repository returns them in reverse order
        _results.Setup(r => r.GetByStageAsync(_data.StageB.Id))
            .ReturnsAsync(_data.StageB.Results.AsEnumerable().Reverse().ToList());

        var results = await _service.GetForStageAsync(_data.StageB.Id);

        Assert.Equal([_data.C, _data.D, _data.B, _data.E, _data.A], results.Select(r => r.Driver));
    }
}
