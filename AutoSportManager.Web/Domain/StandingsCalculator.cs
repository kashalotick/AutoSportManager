using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Domain;

/// <summary>One row of a standings table: place, participant, points, wins.</summary>
public record StandingRow(int Place, string Name, int Points, int Wins);

/// <summary>
/// FR-8. Points = sum of RaceResult.Points; a win = Finished with Position 1.
/// Sort by points desc, then wins desc. Participants without results have 0.
/// Place = index in the sorted list + 1.
/// </summary>
public static class StandingsCalculator
{
    /// <param name="drivers">Drivers of one championship with <see cref="Driver.Results"/> loaded.</param>
    public static IReadOnlyList<StandingRow> ForDrivers(IEnumerable<Driver> drivers)
    {
        var rows = new List<StandingRow>();
        foreach (var driver in drivers)
        {
            var points = driver.Results.Sum(r => r.Points);
            var wins = driver.Results.Count(r => r.Status == ResultStatus.Finished && r.Position == 1);
            var row = new StandingRow(0, driver.FullName, points, wins);
            rows.Add(row);
        }

        rows = rows.OrderByDescending(r => r.Points)
            .ThenByDescending(r => r.Wins)
            .Select((r, i) => r with { Place = i + 1 })
            .ToList();
        return rows;
    }


    /// <param name="teams">Teams of one championship with Drivers and their Results loaded.</param>
    public static IReadOnlyList<StandingRow> ForTeams(IEnumerable<Team> teams)
    {
        var rows = new List<StandingRow>();
        foreach (var team in teams)
        {
            var points = team.Drivers.Sum(d => d.Results.Sum(r => r.Points));
            var wins = team.Drivers.Sum(d =>
                d.Results.Count(r => r.Status == ResultStatus.Finished && r.Position == 1));
            var row = new StandingRow(0, team.Name, points, wins);
            rows.Add(row);
        }

        rows = rows.OrderByDescending(r => r.Points)
            .ThenByDescending(r => r.Wins)
            .Select((r, i) => r with { Place = i + 1 })
            .ToList();

        return rows;
    }
}