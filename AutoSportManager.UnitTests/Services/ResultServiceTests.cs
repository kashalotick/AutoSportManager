namespace AutoSportManager.UnitTests.Services;

public class ResultServiceTests
{
    [Fact(Skip = "TODO")]
    public async Task SaveAsync_ValidResults_SavesWithPoints()
    {
        // TODO: TC-10: 13 drivers; P1..P11 Finished 1..11, P12 DNF, P13 DQ "Reason A"
        // points: 25,18,15,12,10,8,6,4,2,1,0, 0, 0
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SaveAsync_SecondSave_ReplacesPreviousResults()
    {
        // TODO: TC-12: Stage A -> A DQ "Reason B", C 1, D 2, E 3, B 4; old rows of Stage A are gone
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SaveAsync_InvalidResults_ReturnsErrorAndKeepsOldResults()
    {
        // TODO: TC-11: positions 1, 2, 4 for Stage A -> old results of Stage A unchanged
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SaveAsync_StageOfOtherAdmin_ReturnsForbidden()
    {
        // TODO: TC-9: admin2 saves Stage A
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SaveAsync_UnknownStage_ReturnsNotFound()
    {
        // TODO
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task GetForStageAsync_ReturnsFinishedThenDnfThenDq()
    {
        // TODO: Stage B: C, D, B, E, then A (DNF)
        await Task.CompletedTask;
    }
}
