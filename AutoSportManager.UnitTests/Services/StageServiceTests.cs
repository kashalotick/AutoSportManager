namespace AutoSportManager.UnitTests.Services;

// Seeded data: Championship A (admin1) has Stage A 15.03.2027 and Stage B 12.04.2027, both with results.
public class StageServiceTests
{
    [Fact(Skip = "TODO")]
    public async Task CreateAsync_ValidData_AddsStage()
    {
        // TODO: TC-5: "Stage 2", "Track 2", 20.02.2027, 90
        await Task.CompletedTask;
    }

    [Theory(Skip = "TODO")]
    [InlineData(10)]
    [InlineData(1440)]
    public async Task CreateAsync_DurationOnBoundary_Succeeds(int duration)
    {
        // TODO
        await Task.CompletedTask;
    }

    [Theory(Skip = "TODO")]
    [InlineData(9)]
    [InlineData(1441)]
    public async Task CreateAsync_DurationOutOfRange_ReturnsDurationError(int duration)
    {
        // TODO: TC-6 a, b
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task CreateAsync_NameTakenInOtherCase_ReturnsNameError()
    {
        // TODO: TC-6 d: "stage a"
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task CreateAsync_DateTaken_ReturnsDateError()
    {
        // TODO: TC-6 e: 15.03.2027
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task CreateAsync_SameNameInOtherChampionship_Succeeds()
    {
        // TODO: "Stage A" in Championship B by admin2
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task CreateAsync_ChampionshipOfOtherAdmin_ReturnsForbidden()
    {
        // TODO: admin2 -> Championship A
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task UpdateAsync_KeepOwnNameAndDate_Succeeds()
    {
        // TODO: change only Track of Stage A
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task UpdateAsync_MoveToDateOfOtherStage_ReturnsDateError()
    {
        // TODO: Stage A -> 12.04.2027
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task DeleteAsync_StageWithoutResults_Deletes()
    {
        // TODO: create a stage first, then delete it
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task DeleteAsync_StageWithResults_ReturnsErrorAndKeepsStage()
    {
        // TODO: Stage A
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task DeleteAsync_StageOfOtherAdmin_ReturnsForbidden()
    {
        // TODO
        await Task.CompletedTask;
    }
}
