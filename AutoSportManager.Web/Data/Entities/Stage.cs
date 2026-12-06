namespace AutoSportManager.Web.Data.Entities;

public class Stage
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string NormalizedName { get; set; } = "";

    public string Track { get; set; } = "";

    /// <summary>Race date without time; at most one stage per day in a championship.</summary>
    public DateOnly Date { get; set; }

    /// <summary>Race duration in minutes, 10–1440.</summary>
    public int DurationMinutes { get; set; }

    public int ChampionshipId { get; set; }
    public Championship? Championship { get; set; }

    public List<RaceResult> Results { get; set; } = [];
}
