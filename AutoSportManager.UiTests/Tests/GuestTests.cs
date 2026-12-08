using AutoSportManager.UiTests.Infrastructure;
using AutoSportManager.UiTests.Pages;

namespace AutoSportManager.UiTests.Tests;

public class GuestTests : UiTestBase
{
    [Fact]
    public void TC13_GuestViewsAllPages_NoEditButtons()
    {
        var championship = OpenChampionship(TestData.ChampionshipA);
        Assert.Null(championship.CurrentUser);
        Assert.Equal([TestData.StageA, TestData.StageB], championship.StageNames);
        Assert.Equal([TestData.TeamAName, TestData.TeamBName], championship.TeamNames);
        Assert.False(championship.HasOwnerButtons);

        var stage = championship.OpenStage(TestData.StageB);
        Assert.Equal("DNF", stage.Results.Single(r => r.DriverName == TestData.DriverA).Status);
        Assert.False(stage.CanEnterResults);

        var standings = stage.OpenChampionshipStandings();
        Assert.Equal(6, standings.Drivers.Count);
        Assert.Equal(2, standings.Teams.Count);
    }

    [Theory]
    [InlineData("SURNAME C", null, new[] { TestData.DriverC })]
    [InlineData(null, TestData.TeamAName, new[] { TestData.DriverA, TestData.DriverB, TestData.DriverF })]
    [InlineData("0", null, new string[0])] 
    public void TC13_SearchAndFilterDrivers(string? query, string? team, string[] expectedNames)
    {
        var drivers = OpenChampionship(TestData.ChampionshipA).OpenDrivers();

        drivers.Search(query, team);

        Assert.Equal(expectedNames, drivers.DriverNames);
        Assert.Equal(expectedNames.Length == 0, drivers.NothingFound);
    }
}