namespace AutoSportManager.UnitTests.Services;

public class StandingsServiceTests
{
    [Fact(Skip = "TODO")]
    public async Task GetDriverStandingsAsync_SeededData_MatchesTestPlan()
    {
        // TODO: TC-12 step 1: C 43, D 33, A 25 (1 win), B 25 (0), E 24, F 0
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task GetTeamStandingsAsync_SeededData_MatchesTestPlan()
    {
        // TODO: Team B 100, Team A 50
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task GetDriverStandingsAsync_AfterResultsChanged_Recalculated()
    {
        // TODO: TC-12 step 3: after re-saving Stage A -> C 50, D 36, B 27, E 27, A 0, F 0; teams B 113, A 27
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task GetDriverStandingsAsync_ChampionshipWithoutDrivers_ReturnsEmpty()
    {
        // TODO: Championship B
        await Task.CompletedTask;
    }
}
