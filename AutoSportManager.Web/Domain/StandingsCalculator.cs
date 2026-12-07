using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Domain;

public record StandingRow(int Place, string Name, int Points, int Wins);

public static class StandingsCalculator
{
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
            .ThenBy(r => r.Name)
            .Select((r, i) => r with { Place = i + 1 })
            .ToList();
        return rows;
    }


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
            .ThenBy(r => r.Name)
            .Select((r, i) => r with { Place = i + 1 })
            .ToList();

        return rows;
    }
}