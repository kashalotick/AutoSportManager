namespace AutoSportManager.UnitTests.Services;

// Seeded data: team_a has drivers A(1), B(2), F(6); team_b has C(3), D(4), E(5); A has results, F has none.
public class DriverServiceTests
{
    [Fact(Skip = "TODO")]
    public async Task CreateAsync_ValidData_AddsDriverToUsersTeam()
    {
        // TODO: TC-7: "Name G", "Surname G", "Country A", 77 by team_a
        await Task.CompletedTask;
    }

    [Theory(Skip = "TODO")]
    [InlineData(1)]
    [InlineData(999)]
    public async Task CreateAsync_RaceNumberOnBoundary_Succeeds(int number)
    {
        // TODO: careful: 1 is taken by driver A in Championship A -> use a team in Championship B, or pick another test
        await Task.CompletedTask;
    }

    [Theory(Skip = "TODO")]
    [InlineData(0)]
    [InlineData(1000)]
    public async Task CreateAsync_RaceNumberOutOfRange_ReturnsRaceNumberError(int number)
    {
        // TODO: TC-8 a, b
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task CreateAsync_RaceNumberTakenByOtherTeamInChampionship_ReturnsRaceNumberError()
    {
        // TODO: TC-8 c: number 5 (driver E of Team B)
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task CreateAsync_MissingFirstName_ReturnsError()
    {
        // TODO
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task CreateAsync_UserWithoutTeam_ReturnsForbidden()
    {
        // TODO: admin1 tries to add a driver
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task UpdateAsync_OwnDriver_ChangesData()
    {
        // TODO: TC-7: number 77 -> 999
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task UpdateAsync_KeepOwnRaceNumber_Succeeds()
    {
        // TODO: changing only the name must not fail with "number taken" by itself
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task UpdateAsync_DriverOfOtherTeam_ReturnsForbiddenAndDoesNotChange()
    {
        // TODO: TC-9: team_a edits driver C
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task UpdateAsync_UnknownDriver_ReturnsNotFound()
    {
        // TODO
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task DeleteAsync_DriverWithoutResults_Deletes()
    {
        // TODO: driver F
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task DeleteAsync_DriverWithResults_ReturnsErrorAndKeepsDriver()
    {
        // TODO: TC-8 d: driver A
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task DeleteAsync_DriverOfOtherTeam_ReturnsForbidden()
    {
        // TODO
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SearchAsync_PartOfSurnameInOtherCase_FindsDriver()
    {
        // TODO: TC-13 a: "SURNAME C" -> Name C Surname C
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SearchAsync_FilterByTeam_ReturnsOnlyTeamDrivers()
    {
        // TODO: TC-13 b: Team A -> A, B, F
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SearchAsync_QueryAndTeamTogether_AppliesBoth()
    {
        // TODO: "name c" + Team A -> nothing
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SearchAsync_NoMatches_ReturnsEmpty()
    {
        // TODO: TC-13 c: "zzz"
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task SearchAsync_EmptyConditions_ReturnsAllDriversOfChampionship()
    {
        // TODO: 6 drivers
        await Task.CompletedTask;
    }
}
