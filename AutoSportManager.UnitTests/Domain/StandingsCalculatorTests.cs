using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.UnitTests.Domain;

// Build Driver / Team objects in memory with Results filled in; no database needed.
public class StandingsCalculatorTests
{
    [Fact(Skip = "TODO")]
    public void ForDrivers_SumsPointsOfAllStages()
    {
        // TODO: driver with 25 + 18 -> 43
        
    }

    [Fact(Skip = "TODO")]
    public void ForDrivers_SortsByPointsDescending()
    {
        // TODO
    }

    [Fact(Skip = "TODO")]
    public void ForDrivers_EqualPoints_MoreWinsGoesFirst()
    {
        // TODO: A 25 points with 1 win, B 25 points with 0 wins -> A above B (test plan: A and B)
    }

    [Fact(Skip = "TODO")]
    public void ForDrivers_DriverWithoutResults_ShownWithZero()
    {
        // TODO: driver F
    }

    [Fact(Skip = "TODO")]
    public void ForDrivers_DnfAndDqAreNotWins()
    {
        // TODO
    }

    [Fact(Skip = "TODO")]
    public void ForDrivers_PlacesAreOneBased()
    {
        // TODO: Place values 1, 2, 3, ...
    }

    [Fact(Skip = "TODO")]
    public void ForTeams_TeamPointsAreSumOfItsDrivers()
    {
        // TODO: Team A 50, Team B 100 (test plan data)
    }

    [Fact(Skip = "TODO")]
    public void ForTeams_EqualPoints_MoreWinsGoesFirst()
    {
        // TODO
    }

    [Fact(Skip = "TODO")]
    public void ForTeams_TeamWithoutDrivers_ShownWithZero()
    {
        // TODO
    }
}
