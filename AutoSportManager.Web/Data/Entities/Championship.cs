namespace AutoSportManager.Web.Data.Entities;

public class Championship
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    /// <summary>Upper-cased name, used to enforce case-insensitive uniqueness (FR-4).</summary>
    public string NormalizedName { get; set; } = "";

    public string OwnerId { get; set; } = "";
    public AppUser? Owner { get; set; }

    public List<Stage> Stages { get; set; } = [];
    public List<Team> Teams { get; set; } = [];
}
