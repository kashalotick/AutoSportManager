using AutoSportManager.UnitTests.Helpers;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Services;
using Moq;

namespace AutoSportManager.UnitTests.Services;

public class StandingsServiceTests
{
    private readonly TestPlanData _data = new();
    private readonly Mock<IDriverRepository> _drivers = new();
    private readonly Mock<ITeamRepository> _teams = new();
    private readonly StandingsService _service;

    public StandingsServiceTests()
    {
        _drivers.Setup(r => r.GetWithResultsAsync(_data.ChampionshipA.Id)).ReturnsAsync(_data.Drivers);
        _teams.Setup(r => r.GetWithResultsAsync(_data.ChampionshipA.Id)).ReturnsAsync(_data.Teams);
        _service = new StandingsService(_drivers.Object, _teams.Object);
    }

    [Fact]
    public async Task GetDriverStandingsAsync_TestPlanData_MatchesTestPlan()
    {
        var rows = await _service.GetDriverStandingsAsync(_data.ChampionshipA.Id);

        Assert.Equal([43, 33, 25, 25, 24, 0], rows.Select(r => r.Points));
        Assert.Equal(["C", "D", "A", "B", "E", "F"], rows.Select(r => r.Name[^1..]));
    }

    [Fact]
    public async Task GetTeamStandingsAsync_TestPlanData_MatchesTestPlan()
    {
        var rows = await _service.GetTeamStandingsAsync(_data.ChampionshipA.Id);

        Assert.Equal([("Team B", 100), ("Team A", 50)], rows.Select(r => (r.Name, r.Points)));
    }

    [Fact]
    public async Task GetStandings_AfterStageAResultsChanged_Recalculated()
    {
        ReplaceStageAResults(
            TestPlanData.NewResult(_data.A, ResultStatus.DQ, null, "Reason B"),
            TestPlanData.NewResult(_data.C, ResultStatus.Finished, 1),
            TestPlanData.NewResult(_data.D, ResultStatus.Finished, 2),
            TestPlanData.NewResult(_data.E, ResultStatus.Finished, 3),
            TestPlanData.NewResult(_data.B, ResultStatus.Finished, 4));

        var drivers = await _service.GetDriverStandingsAsync(_data.ChampionshipA.Id);
        var teams = await _service.GetTeamStandingsAsync(_data.ChampionshipA.Id);

        Assert.Equal([50, 36, 27, 27, 0, 0], drivers.Select(r => r.Points));
        Assert.Equal(["C", "D", "B", "E", "A", "F"], drivers.Select(r => r.Name[^1..]));
        Assert.Equal([("Team B", 113), ("Team A", 27)], teams.Select(r => (r.Name, r.Points)));
    }

    [Fact]
    public async Task GetDriverStandingsAsync_ChampionshipWithoutDrivers_ReturnsEmpty()
    {
        _drivers.Setup(r => r.GetWithResultsAsync(2)).ReturnsAsync([]);

        var rows = await _service.GetDriverStandingsAsync(2);

        Assert.Empty(rows);
    }

    private void ReplaceStageAResults(params RaceResult[] newResults)
    {
        foreach (var driver in _data.Drivers)
            driver.Results.RemoveAll(r => r.Stage == _data.StageA);
        foreach (var result in newResults)
        {
            result.Stage = _data.StageA;
            result.Driver!.Results.Add(result);
        }
    }
}
