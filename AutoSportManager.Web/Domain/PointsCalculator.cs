using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Domain;

/// <summary>Points per stage (SRS 2.6): 25-18-15-12-10-8-6-4-2-1 for the first ten finishers.</summary>
public static class PointsCalculator
{
    private static readonly int[] PointsByPosition = [25, 18, 15, 12, 10, 8, 6, 4, 2, 1];

    public static int For(ResultStatus status, int? position)
    {
        if (status != ResultStatus.Finished || position is null)
            return 0;

        if (position < 1)
            throw new ArgumentOutOfRangeException(nameof(position), position, "Position must be 1 or greater.");

        return position <= PointsByPosition.Length ? PointsByPosition[position.Value - 1] : 0;
    }
}
