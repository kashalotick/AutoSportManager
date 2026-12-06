using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Domain;

public static class StageResultsSorter
{
    public static IReadOnlyList<RaceResult> Sort(IEnumerable<RaceResult> results)
    {
        return results.OrderBy(r => r.Position).ThenBy(r => r.Status).ToList();
    }
}
