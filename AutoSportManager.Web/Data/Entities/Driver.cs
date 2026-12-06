namespace AutoSportManager.Web.Data.Entities;

public class Driver
{
    public int Id { get; set; }

    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Country { get; set; } = "";

    /// <summary>1–999, unique within the championship (FR-5).</summary>
    public int StartNumber { get; set; }

    public int TeamId { get; set; }
    public Team? Team { get; set; }

    /// <summary>
    /// Copy of Team.ChampionshipId. Stored on the driver so the database itself can
    /// enforce "start number is unique within a championship" with a unique index.
    /// </summary>
    public int ChampionshipId { get; set; }
    public Championship? Championship { get; set; }

    public List<RaceResult> Results { get; set; } = [];

    public string FullName => $"{FirstName} {LastName}";
}
