using AutoSportManager.UiTests.Infrastructure;
using AutoSportManager.UiTests.Pages;

namespace AutoSportManager.UiTests.Tests;

public class AccountTests : UiTestBase
{
    [Fact]
    public void TC01_RegisterTeam_ValidData_TeamCanLogInAndIsListed()
    {
        var name = "Team C";
        var country = "Country A";
        var login = "team_c";

        Open(RegisterTeamPage.Path);
        var page = new RegisterTeamPage(Driver);

        page.RegisterTeam(name, country, TestData.ChampionshipA, login, TestData.Password);
        Assert.Equal(LoginPage.Path, page.CurrentPath);
        
        var loginPage = new LoginPage(Driver);
        loginPage.LogIn(login, TestData.Password);
        
        Assert.Equal("/Team", loginPage.CurrentPath);
        var teamPage = new TeamPage(Driver);
        var teamName = teamPage.TeamName();
        Assert.Equal(name, teamName);

        var championshipPage = teamPage.OpenChampionship();
        Assert.Equal(TestData.ChampionshipA, championshipPage.Name);
        Assert.Contains(name, championshipPage.TeamNames);
    }

    [Theory]
    [InlineData("Login", "ab")]                              // a) too short
    [InlineData("Login", "abcdefghijabcdefghijabcdefghija")] // b) 31 characters
    [InlineData("Password", "Passw0r")]                      // c) 7 characters
    [InlineData("Login", "TEAM_A")]                          // d) taken, case-insensitive
    [InlineData("TeamName", "team a")]                       // e) taken in Championship A
    public void TC02_RegisterTeam_InvalidField_ShowsErrorNearField(string field, string value)
    {
        var data = new Dictionary<string, string>
        {
            ["TeamName"] = "Team C",
            ["Country"] = "Country A",
            ["Login"] = "team_c",
            ["Password"] = TestData.Password,
        };
        data[field] = value;

        Open(RegisterTeamPage.Path);
        var page = new RegisterTeamPage(Driver);

        page.RegisterTeam(data["TeamName"], data["Country"], TestData.ChampionshipA, data["Login"], data["Password"]);

        Assert.Equal(RegisterTeamPage.Path, page.CurrentPath);
        
        Assert.NotEmpty(page.FieldError(field));
        Assert.Null(page.CurrentUser);
    }

    [Fact]
    public void TC03_RegisterAdmin_LogInAndOut_AdminPanelRequiresLogin()
    {
        const string login = "admin3";

        Open(RegisterAdminPage.Path);
        var registerPage = new RegisterAdminPage(Driver);
        registerPage.RegisterAdmin(login, TestData.Password);
        Assert.Equal(LoginPage.Path, registerPage.CurrentPath);

        var loginPage = new LoginPage(Driver);
        loginPage.LogIn(login, TestData.Password);
        Assert.Equal("/Admin", loginPage.CurrentPath);
        Assert.Equal(login, loginPage.CurrentUser);

        loginPage.LogOut();
        Assert.Equal("/", loginPage.CurrentPath);
        Assert.Null(loginPage.CurrentUser);

        Open("/Admin");
        Assert.Equal(LoginPage.Path, loginPage.CurrentPath);
    }

    [Fact]
    public void TC04_LogIn_WrongPassword_ShowsErrorAndStaysGuest()
    {
        var page = OpenLogin();

        page.LogIn(TestData.Admin1, "wrongpass1");

        Assert.Contains("Invalid login or password", page.FormErrors);
        Assert.Null(page.CurrentUser);
    }
}
