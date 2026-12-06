namespace AutoSportManager.UnitTests.Services;

// new AccountService(t.Db, t.UserManager)
public class AccountServiceTests
{
    [Fact(Skip = "TODO")]
    public async Task RegisterTeamAsync_ValidData_CreatesUserWithTeamRoleAndTeam()
    {
        // TODO: TC-1: "Team C", "Country A", Championship A, "team_c", "Passw0rd!"
        // check: user exists, is in role Team, team is bound to user and championship
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task RegisterTeamAsync_PasswordIsStoredAsHash()
    {
        // TODO: NFR-2: user.PasswordHash != "Passw0rd!" and not null
        await Task.CompletedTask;
    }

    [Theory(Skip = "TODO")]
    [InlineData("ab")]
    [InlineData("abcdefghijabcdefghijabcdefghijk")]
    [InlineData("team c")]
    public async Task RegisterTeamAsync_InvalidLogin_ReturnsLoginError(string login)
    {
        // TODO: TC-2 a, b
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task RegisterTeamAsync_ShortPassword_ReturnsPasswordError()
    {
        // TODO: TC-2 c: "Passw0r"
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task RegisterTeamAsync_LoginTakenInOtherCase_ReturnsLoginError()
    {
        // TODO: TC-2 d: "TEAM_A"
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task RegisterTeamAsync_TeamNameTakenInSameChampionship_ReturnsTeamNameError()
    {
        // TODO: TC-2 e: "team a" in Championship A; check no user was created either
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task RegisterTeamAsync_SameTeamNameInOtherChampionship_Succeeds()
    {
        // TODO: "Team A" in Championship B
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task RegisterTeamAsync_UnknownChampionship_ReturnsError()
    {
        // TODO
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task RegisterAdminAsync_ValidData_CreatesUserWithAdminRole()
    {
        // TODO: TC-3: "admin3"
        await Task.CompletedTask;
    }

    [Fact(Skip = "TODO")]
    public async Task RegisterAdminAsync_LoginTakenByTeam_ReturnsLoginError()
    {
        // TODO: login unique among ALL accounts: "team_a"
        await Task.CompletedTask;
    }
}
