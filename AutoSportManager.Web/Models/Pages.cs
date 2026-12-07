using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.Web.Models;


public record ChampionshipPage(Championship Championship, bool IsOwner);

public record StagePage(Stage Stage, IReadOnlyList<RaceResult> Results, bool IsOwner);

public record DriversPage(Championship Championship, List<Driver> Drivers, string? Query, int? TeamId);

public record StandingsPage(Championship Championship, IReadOnlyList<StandingRow> Drivers, IReadOnlyList<StandingRow> Teams);

public record TeamProfilePage(Team Team, List<Driver> Drivers);
