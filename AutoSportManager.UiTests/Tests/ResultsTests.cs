using AutoSportManager.UiTests.Infrastructure;
using AutoSportManager.UiTests.Pages;

namespace AutoSportManager.UiTests.Tests;

public class ResultsTests : UiTestBase
{
    [Fact]
    public void TC10_UC3_EnterResults_PointsAndOrder()
    {
        LogInAs(TestData.Admin1);
        var championship = new AdminPage(Driver).OpenChampionship(TestData.ChampionshipA);
        championship.AddStage().Submit("Stage C", "Track C", "10.05.2027", "60");
        var stage = championship.OpenStage("Stage C");
        var form = stage.EnterResults();

        form.SetResult(TestData.DriverB, "Finished", position: 4);
        form.SetResult(TestData.DriverC, "Finished", position: 1);
        form.SetResult(TestData.DriverD, "Finished", position: 2);
        form.SetResult(TestData.DriverE, "Finished", position: 3);
        form.SetResult(TestData.DriverA, "DNF");
        form.SetResult(TestData.DriverF, "DQ", dqReason: "Reason A");
        form.Save();

        Assert.Equal(
            [
                ("1", TestData.DriverC, "Finished", 25),
                ("2", TestData.DriverD, "Finished", 18),
                ("3", TestData.DriverE, "Finished", 15),
                ("4", TestData.DriverB, "Finished", 12),
                ("", TestData.DriverA, "DNF", 0),
                ("", TestData.DriverF, "DQ", 0),
            ],
            stage.Results.Select(r => (r.Position, r.DriverName, r.Status, r.Points)));
        Assert.Equal("Reason A", stage.Results[5].DqReason);
    }

    [Fact]
    public void TC11a_PositionsWithGap_Rejected() =>
        AssertResultsRejected(form =>
        {
            form.SetResult(TestData.DriverA, "Finished", position: 1);
            form.SetResult(TestData.DriverC, "Finished", position: 2);
            form.SetResult(TestData.DriverD, "Finished", position: 4);
        });

    [Fact]
    public void TC11b_DuplicatePositions_Rejected() =>
        AssertResultsRejected(form =>
        {
            form.SetResult(TestData.DriverA, "Finished", position: 1);
            form.SetResult(TestData.DriverC, "Finished", position: 1);
            form.SetResult(TestData.DriverD, "Finished", position: 2);
        });

    [Fact]
    public void TC11c_DqWithoutReason_Rejected() =>
        AssertResultsRejected(form =>
        {
            form.SetResult(TestData.DriverC, "Finished", position: 1);
            form.SetResult(TestData.DriverA, "DQ");
        });


    private void AssertResultsRejected(Action<ResultsFormPage> fill)
    {
        LogInAs(TestData.Admin1);
        var stage = new AdminPage(Driver).OpenChampionship(TestData.ChampionshipA).OpenStage(TestData.StageA);
        var stagePath = stage.CurrentPath;
        var resultsBefore = stage.Results;
        var form = stage.EnterResults();
        form.ClearAll();
        fill(form);

        form.Save();

        Assert.NotEmpty(form.FormErrors);
        Open(stagePath);
        Assert.Equal(resultsBefore, stage.Results);
    }

    [Fact]
    public void TC12_ResaveResults_StandingsRecalculated()
    {
        var standings = OpenChampionship(TestData.ChampionshipA).OpenStandings();

        Assert.Equal(
            [
                (TestData.DriverC, 43, 1), (TestData.DriverD, 33, 0), (TestData.DriverA, 25, 1),
                (TestData.DriverB, 25, 0), (TestData.DriverE, 24, 0), (TestData.DriverF, 0, 0),
            ],
            standings.Drivers.Select(s => (s.Name, s.Points, s.Wins)));
        Assert.Equal([(TestData.TeamBName, 100), (TestData.TeamAName, 50)], standings.Teams.Select(s => (s.Name, s.Points)));

        LogInAs(TestData.Admin1);
        var form = new AdminPage(Driver).OpenChampionship(TestData.ChampionshipA).OpenStage(TestData.StageA).EnterResults();
        form.ClearAll();
        form.SetResult(TestData.DriverA, "DQ", dqReason: "Reason B");
        form.SetResult(TestData.DriverC, "Finished", position: 1);
        form.SetResult(TestData.DriverD, "Finished", position: 2);
        form.SetResult(TestData.DriverE, "Finished", position: 3);
        form.SetResult(TestData.DriverB, "Finished", position: 4);
        form.Save();

        standings = new StagePage(Driver).OpenChampionshipStandings();

        Assert.Equal(
            [
                (TestData.DriverC, 50), (TestData.DriverD, 36), (TestData.DriverB, 27),
                (TestData.DriverE, 27), (TestData.DriverA, 0), (TestData.DriverF, 0),
            ],
            standings.Drivers.Select(s => (s.Name, s.Points)));
        Assert.Equal([(TestData.TeamBName, 113), (TestData.TeamAName, 27)], standings.Teams.Select(s => (s.Name, s.Points)));
    }
}
