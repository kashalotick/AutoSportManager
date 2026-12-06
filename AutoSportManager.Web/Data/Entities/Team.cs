namespace AutoSportManager.Web.Data.Entities;

public class Team
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    /// <summary>Upper-cased name: unique within a championship, case-insensitive (FR-1).</summary>
    public string NormalizedName { get; set; } = "";

    public string Country { get; set; } = "";

    public int ChampionshipId { get; set; }
    public Championship? Championship { get; set; }

    /// <summary>The account of this team; one account = one team = one championship.</summary>
    public string UserId { get; set; } = "";
    public AppUser? User { get; set; }

    public List<Driver> Drivers { get; set; } = [];
}
