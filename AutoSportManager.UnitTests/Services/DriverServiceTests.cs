using AutoSportManager.UnitTests.Helpers;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Services;
using Moq;

namespace AutoSportManager.UnitTests.Services;

public class DriverServiceTests
{
    private readonly TestPlanData _data = new();
    private readonly Mock<IDriverRepository> _drivers = new();
    private readonly Mock<ITeamRepository> _teams = new();
    private readonly DriverService _service;

    public DriverServiceTests()
    {
        _teams.Setup(r => r.GetByUserAsync(TestPlanData.TeamAUserId)).ReturnsAsync(_data.TeamA);
        _teams.Setup(r => r.GetByUserAsync(TestPlanData.TeamBUserId)).ReturnsAsync(_data.TeamB);
        foreach (var driver in _data.Drivers)
            _drivers.Setup(r => r.GetByIdAsync(driver.Id)).ReturnsAsync(driver);
        _drivers.Setup(r => r.GetByChampionshipAsync(_data.ChampionshipA.Id)).ReturnsAsync(_data.Drivers);

        _service = new DriverService(_drivers.Object, _teams.Object);
    }

    private static DriverInput DriverG(int raceNumber = 77) => new("Name G", "Surname G", "Country A", raceNumber);


    [Fact]
    public async Task CreateAsync_ValidData_AddsDriverToUsersTeam()
    {
        var result = await _service.CreateAsync(TestPlanData.TeamAUserId, DriverG());

        Assert.True(result.Succeeded);
        _drivers.Verify(r => r.AddAsync(It.Is<Driver>(d =>
            d.FirstName == "Name G" && d.LastName == "Surname G" && d.RaceNumber == 77 &&
            d.TeamId == _data.TeamA.Id && d.ChampionshipId == _data.ChampionshipA.Id)), Times.Once);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(999)]
    public async Task CreateAsync_RaceNumberOnBoundary_Succeeds(int number)
    {
        var result = await _service.CreateAsync(TestPlanData.TeamAUserId, DriverG(number));

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1000)]
    public async Task CreateAsync_RaceNumberOutOfRange_ReturnsRaceNumberError(int number)
    {
        var result = await _service.CreateAsync(TestPlanData.TeamAUserId, DriverG(number));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("RaceNumber"));
        _drivers.Verify(r => r.AddAsync(It.IsAny<Driver>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_RaceNumberTakenInChampionship_ReturnsRaceNumberError()
    {
        _drivers.Setup(r => r.RaceNumberExistsAsync(_data.ChampionshipA.Id, 5, null)).ReturnsAsync(true);

        var result = await _service.CreateAsync(TestPlanData.TeamAUserId, DriverG(5));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("RaceNumber"));
        _drivers.Verify(r => r.AddAsync(It.IsAny<Driver>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_MissingFirstName_ReturnsFirstNameError(string firstName)
    {
        var result = await _service.CreateAsync(TestPlanData.TeamAUserId, DriverG() with { FirstName = firstName });

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("FirstName"));
        _drivers.Verify(r => r.AddAsync(It.IsAny<Driver>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_UserWithoutTeam_ReturnsForbidden()
    {
        var result = await _service.CreateAsync(TestPlanData.Admin1Id, DriverG());

        Assert.Equal(ServiceStatus.Forbidden, result.Status);
        _drivers.Verify(r => r.AddAsync(It.IsAny<Driver>()), Times.Never);
    }


    [Fact]
    public async Task UpdateAsync_OwnDriver_ChangesData()
    {
        var result = await _service.UpdateAsync(TestPlanData.TeamAUserId, _data.B.Id,
            new DriverInput("Name B", "Surname B", "Country A", 999));

        Assert.True(result.Succeeded);
        Assert.Equal(999, _data.B.RaceNumber);
        _drivers.Verify(r => r.UpdateAsync(_data.B), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_KeepOwnRaceNumber_DriverItselfIsNotAConflict()
    {
        var result = await _service.UpdateAsync(TestPlanData.TeamAUserId, _data.B.Id,
            new DriverInput("New name", "Surname B", "Country A", 2));

        Assert.True(result.Succeeded);
        _drivers.Verify(r => r.RaceNumberExistsAsync(_data.ChampionshipA.Id, 2, _data.B.Id), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DriverOfOtherTeam_ReturnsForbiddenAndDoesNotChange()
    {
        var result = await _service.UpdateAsync(TestPlanData.TeamAUserId, _data.C.Id, DriverG());

        Assert.Equal(ServiceStatus.Forbidden, result.Status);
        Assert.Equal("Name C", _data.C.FirstName);
        _drivers.Verify(r => r.UpdateAsync(It.IsAny<Driver>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_UnknownDriver_ReturnsNotFound()
    {
        var result = await _service.UpdateAsync(TestPlanData.TeamAUserId, 999, DriverG());

        Assert.Equal(ServiceStatus.NotFound, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_InvalidRaceNumber_ReturnsErrorAndDoesNotChange()
    {
        var result = await _service.UpdateAsync(TestPlanData.TeamAUserId, _data.B.Id, DriverG(0));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.Equal(2, _data.B.RaceNumber);
        _drivers.Verify(r => r.UpdateAsync(It.IsAny<Driver>()), Times.Never);
    }


    [Fact]
    public async Task DeleteAsync_DriverWithoutResults_Deletes()
    {
        _drivers.Setup(r => r.HasResultsAsync(_data.F.Id)).ReturnsAsync(false);

        var result = await _service.DeleteAsync(TestPlanData.TeamAUserId, _data.F.Id);

        Assert.True(result.Succeeded);
        _drivers.Verify(r => r.DeleteAsync(_data.F), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DriverWithResults_ReturnsErrorAndKeepsDriver()
    {
        // TC-8 d: driver A has results
        _drivers.Setup(r => r.HasResultsAsync(_data.A.Id)).ReturnsAsync(true);

        var result = await _service.DeleteAsync(TestPlanData.TeamAUserId, _data.A.Id);

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        _drivers.Verify(r => r.DeleteAsync(It.IsAny<Driver>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_DriverOfOtherTeam_ReturnsForbidden()
    {
        var result = await _service.DeleteAsync(TestPlanData.TeamBUserId, _data.F.Id);

        Assert.Equal(ServiceStatus.Forbidden, result.Status);
        _drivers.Verify(r => r.DeleteAsync(It.IsAny<Driver>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_UnknownDriver_ReturnsNotFound()
    {
        var result = await _service.DeleteAsync(TestPlanData.TeamAUserId, 999);

        Assert.Equal(ServiceStatus.NotFound, result.Status);
    }


    [Fact]
    public async Task SearchAsync_PartOfSurnameInOtherCase_FindsDriver()
    {
        var found = await _service.SearchAsync(_data.ChampionshipA.Id, "SURNAME C", null);

        Assert.Equal([_data.C], found);
    }

    [Fact]
    public async Task SearchAsync_FullNameInOtherCase_FindsDriver()
    {
        var found = await _service.SearchAsync(_data.ChampionshipA.Id, "name d surname d", null);

        Assert.Equal([_data.D], found);
    }

    [Fact]
    public async Task SearchAsync_FilterByTeam_ReturnsOnlyTeamDrivers()
    {
        // TC-13 b
        var found = await _service.SearchAsync(_data.ChampionshipA.Id, null, _data.TeamA.Id);

        Assert.Equal([_data.A, _data.B, _data.F], found);
    }

    [Fact]
    public async Task SearchAsync_QueryAndTeamTogether_AppliesBoth()
    {
        // C is in Team B, so nothing is found in Team A
        var found = await _service.SearchAsync(_data.ChampionshipA.Id, "name c", _data.TeamA.Id);

        Assert.Empty(found);
    }

    [Fact]
    public async Task SearchAsync_NoMatches_ReturnsEmpty()
    {
        var found = await _service.SearchAsync(_data.ChampionshipA.Id, "0", null);

        Assert.Empty(found);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task SearchAsync_EmptyConditions_ReturnsAllDriversOfChampionship(string? query)
    {
        var found = await _service.SearchAsync(_data.ChampionshipA.Id, query, null);

        Assert.Equal(6, found.Count);
    }
}
