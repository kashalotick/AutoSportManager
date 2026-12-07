using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Domain;

public static class ResultsValidator
{
    public const int MaxDqReasonLength = 200;

    public const string UnknownDriver = "Some drivers do not belong to this championship.";
    public const string DuplicateDriver = "A driver can appear in the results only once.";
    public const string MissingPosition = "A finished driver must have a position.";
    public const string UnexpectedPosition = "DNF and DQ drivers must not have a position.";
    public const string BadPositions = "Positions of finished drivers must be 1, 2, 3… without gaps or duplicates.";
    public const string MissingDqReason = "A disqualified driver must have a reason.";
    public const string LongDqReason = "The disqualification reason must be at most 200 characters.";
    public const string UnexpectedDqReason = "Only a disqualified driver can have a reason.";

    public static IReadOnlyList<string> Validate(
        IReadOnlyCollection<ResultEntry> entries,
        IReadOnlySet<int> championshipDriverIds)
    {
        var errors = new List<string>();
        var finished = entries.Where(e => e.Status == ResultStatus.Finished).ToList();
        var notFinished = entries.Where(e => e.Status != ResultStatus.Finished).ToList();
        var dq = entries.Where(e => e.Status == ResultStatus.DQ).ToList();

        if (entries.Any(e => !championshipDriverIds.Contains(e.DriverId)))
            errors.Add(UnknownDriver);

        if (entries.GroupBy(e => e.DriverId).Any(g => g.Count() > 1))
            errors.Add(DuplicateDriver);

        if (finished.Any(e => e.Position is null))
            errors.Add(MissingPosition);

        if (notFinished.Any(e => e.Position is not null))
            errors.Add(UnexpectedPosition);

        var positions = finished.Where(e => e.Position is not null).Select(e => e.Position!.Value).Order();
        if (!positions.SequenceEqual(Enumerable.Range(1, positions.Count())))
            errors.Add(BadPositions);

        if (dq.Any(e => string.IsNullOrWhiteSpace(e.DqReason)))
            errors.Add(MissingDqReason);

        if (dq.Any(e => e.DqReason?.Trim().Length > MaxDqReasonLength))
            errors.Add(LongDqReason);

        if (entries.Any(e => e.Status != ResultStatus.DQ && !string.IsNullOrWhiteSpace(e.DqReason)))
            errors.Add(UnexpectedDqReason);

        return errors;
    }
}
