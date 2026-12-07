using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Services;
using Moq;

namespace AutoSportManager.UnitTests.Services;

public class AccountServiceTests
{
    private const int ChampionshipAId = 1;

    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IChampionshipRepository> _championships = new();
    private readonly Mock<ITeamRepository> _teams = new();
    private readonly AccountService _service;

    public AccountServiceTests()
    {
        _championships.Setup(r => r.GetByIdAsync(ChampionshipAId))
            .ReturnsAsync(new Championship { Id = ChampionshipAId, Name = "Championship A" });
        _service = new AccountService(_users.Object, _championships.Object, _teams.Object);
    }

    private static TeamRegistration TeamC(string login = "team_c", string password = "Passw0rd!") =>
        new("Team C", "Country A", ChampionshipAId, login, password);

    private void VerifyNoAccountCreated() =>
        _users.Verify(r => r.CreateTeamAccountAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Team>()), Times.Never);

    [Fact]
    public async Task RegisterTeamAsync_ValidData_CreatesAccountWithTeam()
    {
        var result = await _service.RegisterTeamAsync(TeamC());

        Assert.True(result.Succeeded);
        _users.Verify(r => r.CreateTeamAccountAsync("team_c", "Passw0rd!", It.Is<Team>(t =>
            t.Name == "Team C" && t.NormalizedName == "TEAM C" &&
            t.Country == "Country A" && t.ChampionshipId == ChampionshipAId)), Times.Once);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("abcdefghijabcdefghijabcdefghijk")] // 31
    [InlineData("team c")]
    public async Task RegisterTeamAsync_InvalidLogin_ReturnsLoginError(string login)
    {
        var result = await _service.RegisterTeamAsync(TeamC(login: login));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Login"));
        VerifyNoAccountCreated();
    }

    [Fact]
    public async Task RegisterTeamAsync_ShortPassword_ReturnsPasswordError()
    {
        var result = await _service.RegisterTeamAsync(TeamC(password: "Passw0r"));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Password"));
        VerifyNoAccountCreated();
    }

    [Fact]
    public async Task RegisterTeamAsync_LoginTaken_ReturnsLoginError()
    {
        _users.Setup(r => r.LoginExistsAsync("TEAM_A")).ReturnsAsync(true);

        var result = await _service.RegisterTeamAsync(TeamC(login: "TEAM_A"));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Login"));
        VerifyNoAccountCreated();
    }

    [Fact]
    public async Task RegisterTeamAsync_TeamNameTakenInSameChampionship_ReturnsTeamNameError()
    {
        _teams.Setup(r => r.NameExistsAsync(ChampionshipAId, "TEAM A")).ReturnsAsync(true);

        var result = await _service.RegisterTeamAsync(
            new TeamRegistration("team a", "Country A", ChampionshipAId, "team_c", "Passw0rd!"));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("TeamName"));
        VerifyNoAccountCreated();
    }

    [Fact]
    public async Task RegisterTeamAsync_UnknownChampionship_ReturnsChampionshipError()
    {
        var result = await _service.RegisterTeamAsync(
            new TeamRegistration("Team C", "Country A", 999, "team_c", "Passw0rd!"));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("ChampionshipId"));
        VerifyNoAccountCreated();
    }

    [Fact]
    public async Task RegisterTeamAsync_EmptyFields_ReturnsErrorForEachField()
    {
        var result = await _service.RegisterTeamAsync(new TeamRegistration(" ", "", ChampionshipAId, "", ""));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.Equal(["Country", "Login", "Password", "TeamName"], result.Errors.Keys.Order());
        VerifyNoAccountCreated();
    }

    [Fact]
    public async Task RegisterAdminAsync_ValidData_CreatesAdmin()
    {
        var result = await _service.RegisterAdminAsync(new AdminRegistration("admin3", "Passw0rd!"));

        Assert.True(result.Succeeded);
        _users.Verify(r => r.CreateAdminAsync("admin3", "Passw0rd!"), Times.Once);
    }

    [Fact]
    public async Task RegisterAdminAsync_LoginTakenByTeam_ReturnsLoginError()
    {
        _users.Setup(r => r.LoginExistsAsync("team_a")).ReturnsAsync(true);

        var result = await _service.RegisterAdminAsync(new AdminRegistration("team_a", "Passw0rd!"));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Login"));
        _users.Verify(r => r.CreateAdminAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAdminAsync_ShortPassword_ReturnsPasswordError()
    {
        var result = await _service.RegisterAdminAsync(new AdminRegistration("admin3", "short"));

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Password"));
        _users.Verify(r => r.CreateAdminAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}
