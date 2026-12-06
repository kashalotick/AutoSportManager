namespace AutoSportManager.Web.Data.Entities;

public enum ResultStatus
{
    Finished = 0,
    DNF = 1,
    DQ = 2,
}

/// <summary>Result of one driver in one stage (FR-7). The pair (StageId, DriverId) is unique.</summary>
public class RaceResult
{
    public int Id { get; set; }

    public int StageId { get; set; }
    public Stage? Stage { get; set; }

    public int DriverId { get; set; }
    public Driver? Driver { get; set; }

    public ResultStatus Status { get; set; }

    /// <summary>Finishing position; only for <see cref="ResultStatus.Finished"/>.</summary>
    public int? Position { get; set; }

    public int Points { get; set; }

    /// <summary>Disqualification reason (up to 200 chars); only for <see cref="ResultStatus.DQ"/>.</summary>
    public string? DqReason { get; set; }
}
