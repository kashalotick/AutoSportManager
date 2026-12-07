using AutoSportManager.UnitTests.Helpers;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.UnitTests.Domain;

public class StandingsCalculatorTests
{
    private readonly TestPlanData _data = new();

    [Fact]
    public void ForDrivers_TestPlanData_MatchesExpectedTable()
    {
        var rows = StandingsCalculator.ForDrivers(_data.Drivers);

        Assert.Equal(
        [
            new StandingRow(1, "Name C Surname C", 43, 1),
            new StandingRow(2, "Name D Surname D", 33, 0),
            new StandingRow(3, "Name A Surname A", 25, 1),
            new StandingRow(4, "Name B Surname B", 25, 0),
            new StandingRow(5, "Name E Surname E", 24, 0),
            new StandingRow(6, "Name F Surname F", 0, 0),
        ], rows);
    }

    [Fact]
    public void ForDrivers_SumsPointsOfAllStages()
    {
        var rows = StandingsCalculator.ForDrivers([_data.C]);

        Assert.Equal(43, Assert.Single(rows).Points);
    }

    [Fact]
    public void ForDrivers_EqualPoints_MoreWinsGoesFirst()
    {
        var rows = StandingsCalculator.ForDrivers([_data.B, _data.A]);

        Assert.Equal(["Name A Surname A", "Name B Surname B"], rows.Select(r => r.Name));
    }

    [Fact]
    public void ForDrivers_DriverWithoutResults_ShownWithZero()
    {
        var rows = StandingsCalculator.ForDrivers([_data.F]);

        var row = Assert.Single(rows);
        Assert.Equal(0, row.Points);
        Assert.Equal(0, row.Wins);
    }

    [Fact]
    public void ForDrivers_DnfAndDqAreNotWins()
    {
        _data.F.Results.Add(TestPlanData.NewResult(_data.F, ResultStatus.DNF, null));
        _data.F.Results.Add(TestPlanData.NewResult(_data.F, ResultStatus.DQ, null, "Reason A"));

        var row = Assert.Single(StandingsCalculator.ForDrivers([_data.F]));

        Assert.Equal(0, row.Wins);
        Assert.Equal(0, row.Points);
    }

    [Fact]
    public void ForDrivers_PlacesAreOneBased()
    {
        var rows = StandingsCalculator.ForDrivers(_data.Drivers);

        Assert.Equal([1, 2, 3, 4, 5, 6], rows.Select(r => r.Place));
    }

    [Fact]
    public void ForDrivers_NoDrivers_ReturnsEmpty()
    {
        Assert.Empty(StandingsCalculator.ForDrivers([]));
    }

    [Fact]
    public void ForTeams_TeamPointsAreSumOfItsDrivers()
    {
        // Team B: C 43 + D 33 + E 24 = 100; Team A: A 25 + B 25 + F 0 = 50
        var rows = StandingsCalculator.ForTeams(_data.Teams);

        Assert.Equal(
        [
            new StandingRow(1, "Team B", 100, 1),
            new StandingRow(2, "Team A", 50, 1),
        ], rows);
    }

    [Fact]
    public void ForTeams_EqualPoints_MoreWinsGoesFirst()
    {
        var teamX = new Team { Name = "Team X" };
        var teamY = new Team { Name = "Team Y" };
        var x = new Driver { Team = teamX };
        var y = new Driver { Team = teamY };
        teamX.Drivers.Add(x);
        teamY.Drivers.Add(y);
        // X: 18 + 18 = 36, no wins; Y: 25 + 6 + 4 + 1 = 36, one win
        x.Results.AddRange([TestPlanData.NewResult(x, ResultStatus.Finished, 2), TestPlanData.NewResult(x, ResultStatus.Finished, 2)]);
        y.Results.AddRange([
            TestPlanData.NewResult(y, ResultStatus.Finished, 1), TestPlanData.NewResult(y, ResultStatus.Finished, 7),
            TestPlanData.NewResult(y, ResultStatus.Finished, 8), TestPlanData.NewResult(y, ResultStatus.Finished, 10)]);

        var rows = StandingsCalculator.ForTeams([teamX, teamY]);

        Assert.Equal(["Team Y", "Team X"], rows.Select(r => r.Name));
        Assert.All(rows, r => Assert.Equal(36, r.Points));
    }

    [Fact]
    public void ForTeams_TeamWithoutDrivers_ShownWithZero()
    {
        var rows = StandingsCalculator.ForTeams([new Team { Name = "Team C" }]);

        Assert.Equal(new StandingRow(1, "Team C", 0, 0), Assert.Single(rows));
    }
}
