using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Domain;

public static class StageResultsSorter
{
    public static IReadOnlyList<RaceResult> Sort(IEnumerable<RaceResult> results) =>
        results
            .OrderBy(r => r.Status) 
            .ThenBy(r => r.Position)
            .ThenBy(r => r.Driver?.LastName)
            .ToList();
}
