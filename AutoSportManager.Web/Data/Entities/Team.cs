namespace AutoSportManager.Web.Data.Entities;

public class Team
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string NormalizedName { get; set; } = "";

    public string Country { get; set; } = "";

    public int ChampionshipId { get; set; }
    public Championship? Championship { get; set; }

    public string UserId { get; set; } = "";
    public AppUser? User { get; set; }

    public List<Driver> Drivers { get; set; } = [];
}
