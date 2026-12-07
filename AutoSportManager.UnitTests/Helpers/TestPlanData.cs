using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.UnitTests.Helpers;

public class TestPlanData
{
    public const string Admin1Id = "admin1-id";
    public const string Admin2Id = "admin2-id";
    public const string TeamAUserId = "team_a-id";
    public const string TeamBUserId = "team_b-id";

    public Championship ChampionshipA { get; }
    public Team TeamA { get; }
    public Team TeamB { get; }
    public Driver A { get; }
    public Driver B { get; }
    public Driver C { get; }
    public Driver D { get; }
    public Driver E { get; }
    public Driver F { get; }
    public Stage StageA { get; }
    public Stage StageB { get; }

    public List<Driver> Drivers => [A, B, C, D, E, F];
    public List<Team> Teams => [TeamA, TeamB];

    public TestPlanData()
    {
        ChampionshipA = new Championship
        {
            Id = 1, Name = "Championship A", NormalizedName = "CHAMPIONSHIP A", OwnerId = Admin1Id,
        };

        TeamA = NewTeam(1, "Team A", TeamAUserId);
        TeamB = NewTeam(2, "Team B", TeamBUserId);

        A = NewDriver(1, "A", 1, TeamA);
        B = NewDriver(2, "B", 2, TeamA);
        F = NewDriver(6, "F", 6, TeamA);
        C = NewDriver(3, "C", 3, TeamB);
        D = NewDriver(4, "D", 4, TeamB);
        E = NewDriver(5, "E", 5, TeamB);

        StageA = NewStage(1, "Stage A", new DateOnly(2027, 3, 15));
        StageB = NewStage(2, "Stage B", new DateOnly(2027, 4, 12));

        AddResult(StageA, A, ResultStatus.Finished, 1);
        AddResult(StageA, C, ResultStatus.Finished, 2);
        AddResult(StageA, D, ResultStatus.Finished, 3);
        AddResult(StageA, E, ResultStatus.Finished, 4);
        AddResult(StageA, B, ResultStatus.Finished, 5);

        AddResult(StageB, C, ResultStatus.Finished, 1);
        AddResult(StageB, D, ResultStatus.Finished, 2);
        AddResult(StageB, B, ResultStatus.Finished, 3);
        AddResult(StageB, E, ResultStatus.Finished, 4);
        AddResult(StageB, A, ResultStatus.DNF, null);
    }

    public static RaceResult NewResult(Driver driver, ResultStatus status, int? position, string? reason = null) =>
        new()
        {
            DriverId = driver.Id, Driver = driver, Status = status, Position = position,
            Points = PointsCalculator.For(status, position), DqReason = reason,
        };

    private Team NewTeam(int id, string name, string userId)
    {
        var team = new Team
        {
            Id = id, Name = name, NormalizedName = name.ToUpperInvariant(), Country = "Country " + name[^1],
            ChampionshipId = ChampionshipA.Id, Championship = ChampionshipA, UserId = userId,
        };
        ChampionshipA.Teams.Add(team);
        return team;
    }

    private Driver NewDriver(int id, string letter, int raceNumber, Team team)
    {
        var driver = new Driver
        {
            Id = id, FirstName = "Name " + letter, LastName = "Surname " + letter, Country = team.Country,
            RaceNumber = raceNumber, TeamId = team.Id, Team = team, ChampionshipId = ChampionshipA.Id,
        };
        team.Drivers.Add(driver);
        return driver;
    }

    private Stage NewStage(int id, string name, DateOnly date)
    {
        var stage = new Stage
        {
            Id = id, Name = name, NormalizedName = name.ToUpperInvariant(), Track = "Track " + name[^1],
            Date = date, DurationMinutes = 90, ChampionshipId = ChampionshipA.Id, Championship = ChampionshipA,
        };
        ChampionshipA.Stages.Add(stage);
        return stage;
    }

    private static void AddResult(Stage stage, Driver driver, ResultStatus status, int? position)
    {
        var result = NewResult(driver, status, position);
        result.StageId = stage.Id;
        result.Stage = stage;
        stage.Results.Add(result);
        driver.Results.Add(result);
    }
}
