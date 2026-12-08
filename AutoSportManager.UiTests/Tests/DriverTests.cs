using AutoSportManager.UiTests.Infrastructure;
using AutoSportManager.UiTests.Pages;

namespace AutoSportManager.UiTests.Tests;

public class DriverTests : UiTestBase
{
    private const string DriverG = "Name G Surname G";

    [Fact]
    public void TC07_UC2_AddEditDeleteDriver()
    {
        LogInAs(TestData.TeamA);
        var team = new TeamPage(Driver);

        team.AddDriver().Submit("Name G", "Surname G", "Country A", "77");
        Assert.Contains(team.Drivers, d => d.Name == DriverG && d.RaceNumber == 77);

        team.EditDriver(DriverG).SubmitRaceNumber("999");
        Assert.Contains(team.Drivers, d => d.Name == DriverG && d.RaceNumber == 999);

        team.DeleteDriver(DriverG);
        Assert.DoesNotContain(team.Drivers, d => d.Name == DriverG);
    }

    [Theory]
    [InlineData("0")]    // out of range
    [InlineData("1000")] // out of range
    [InlineData("5")]    // taken by driver E (Team B)
    public void TC08_AddDriver_InvalidRaceNumber_ShowsError(string raceNumber)
    {
        LogInAs(TestData.TeamA);
        var team = new TeamPage(Driver);
        var driversBefore = team.Drivers;
        var form = team.AddDriver();

        form.Submit("Name G", "Surname G", "Country A", raceNumber);

        Assert.Equal(DriverFormPage.AddPath, form.CurrentPath);
        Assert.NotEmpty(form.FieldError("RaceNumber"));

        Open(TeamPage.Path);
        Assert.Equal(driversBefore, team.Drivers);
    }

    [Fact]
    public void TC08d_DeleteDriverWithResults_Refused()
    {
        LogInAs(TestData.TeamA);
        var team = new TeamPage(Driver);

        team.DeleteDriver(TestData.DriverA);

        Assert.NotNull(team.FlashError);
        Assert.Contains(team.Drivers, d => d.Name == TestData.DriverA);
    }
}
