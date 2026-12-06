using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Domain;

/// <summary>FR-7: checks a whole set of stage results before saving.</summary>
public static class ResultsValidator
{
    public const int MaxDqReasonLength = 200;

    /// <param name="entries">Rows submitted for the stage.</param>
    /// <param name="championshipDriverIds">Ids of all drivers of the stage's championship.</param>
    /// <returns>Error messages; empty list means the results are valid.</returns>
    public static IReadOnlyList<string> Validate(
        IReadOnlyCollection<ResultEntry> entries,
        IReadOnlySet<int> championshipDriverIds)
    {
        
        var driverDup = new HashSet<int>();
        var finishedPosition = new HashSet<int>();
        foreach (var entry in entries)
        {
            var isInChampionship = championshipDriverIds.Contains(entry.DriverId);
            var hasDup = driverDup.Contains(entry.DriverId);
            var isValidByStatus = entry.Status switch
            {
                ResultStatus.DQ => ValidateDq(entry),
                ResultStatus.DNF => ValidateDnf(entry),
                ResultStatus.Finished => ValidateFinished(entry),
                _ => throw new ArgumentOutOfRangeException(
                    nameof(entry.Status), entry.Status, "Invalid status."
                )
            };
            var isFinishPositionValid = true;
            if (entry.Position != null)
            {
                var finishedPositionDup = finishedPosition.Contains((int)entry.Position);
                if (finishedPositionDup)
                {
                    isFinishPositionValid = false;
                }
                else
                {
                    finishedPosition.Add((int)entry.Position);
                }
            }
            var isValid = isInChampionship && !hasDup && isValidByStatus && isFinishPositionValid;
            if (isValid)
            {
                driverDup.Add(entry.DriverId);
            }
            else
            {
                return new[] { "invalid" };
            }

        }
        // TODO, one message per broken rule:
        //  - every DriverId is in championshipDriverIds
        //  - every driver appears at most once
        //  - Finished: Position is required
        //  - DNF / DQ: Position must be null
        //  - positions of Finished drivers are exactly 1..K (K = number of Finished), no gaps, no duplicates
        //  - DQ: DqReason is required (not blank) and at most 200 chars
        //  - Finished / DNF: DqReason must be empty
        throw new NotImplementedException();
    }

    private static bool ValidateFinished(ResultEntry entry)
    {
        if (entry.Status != ResultStatus.Finished)
            return false;
        if (entry.DqReason != null)
            return false;
        if (entry.Position == null || entry.Position < 1)
            return false;
        
        
        return true;
    }

    private static bool ValidateDnf(ResultEntry entry)
    {
        if (entry.Status != ResultStatus.DNF)
            return false;
        if (entry.DqReason != null)
            return false;
        if (entry.Position != null)
            return false;
        
        return true;
    }

    private static bool ValidateDq(ResultEntry entry)
    {
        if (entry.Status != ResultStatus.DQ)
            return false;
        if (entry.DqReason == null)
            return false;
        if (string.IsNullOrWhiteSpace(entry.DqReason))
            return false;
        if (entry.DqReason.Length > MaxDqReasonLength)
            return false;
        if (entry.Position != null)
            return false;
        
        return true;
    }
    
}
