using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Data;

/// <summary>
/// Applies EF Core migrations, creates the roles and, on an empty database,
/// fills in the demo data from the test plan (Appendix D).
/// </summary>
public static class DbInitializer
{
    public const string DemoPassword = "Passw0rd!";

    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (configuration.GetValue<bool>("Database:SeedDemoData") && !await db.Users.AnyAsync())
            await SeedDemoDataAsync(db, userManager);
    }

    /// <summary>
    /// Test data from the test plan, Appendix D. Expected standings for Championship A:
    /// drivers C 43, D 33, A 25 (1 win), B 25 (0 wins), E 24, F 0; teams: Team B 100, Team A 50.
    /// </summary>
    public static async Task SeedDemoDataAsync(AppDbContext db, UserManager<AppUser> userManager)
    {
        var admin1 = await CreateUserAsync(userManager, "admin1", Roles.Admin);
        var admin2 = await CreateUserAsync(userManager, "admin2", Roles.Admin);
        var teamAUser = await CreateUserAsync(userManager, "team_a", Roles.Team);
        var teamBUser = await CreateUserAsync(userManager, "team_b", Roles.Team);

        var champA = NewChampionship("Championship A", admin1);
        var champB = NewChampionship("Championship B", admin2);
        db.Championships.AddRange(champA, champB);

        var teamA = NewTeam("Team A", "Country A", champA, teamAUser);
        var teamB = NewTeam("Team B", "Country B", champA, teamBUser);
        db.Teams.AddRange(teamA, teamB);

        var a = NewDriver("Name A", "Surname A", 1, teamA, champA);
        var b = NewDriver("Name B", "Surname B", 2, teamA, champA);
        var f = NewDriver("Name F", "Surname F", 6, teamA, champA);
        var c = NewDriver("Name C", "Surname C", 3, teamB, champA);
        var d = NewDriver("Name D", "Surname D", 4, teamB, champA);
        var e = NewDriver("Name E", "Surname E", 5, teamB, champA);
        db.Drivers.AddRange(a, b, f, c, d, e);

        var stageA = NewStage("Stage A", "Track A", new DateOnly(2027, 3, 15), 90, champA);
        var stageB = NewStage("Stage B", "Track B", new DateOnly(2027, 4, 12), 90, champA);
        db.Stages.AddRange(stageA, stageB);

        // Stage A: A 1, C 2, D 3, E 4, B 5 (F did not take part)
        db.RaceResults.AddRange(
            Finished(stageA, a, 1), Finished(stageA, c, 2), Finished(stageA, d, 3),
            Finished(stageA, e, 4), Finished(stageA, b, 5));

        // Stage B: C 1, D 2, B 3, E 4, A DNF
        db.RaceResults.AddRange(
            Finished(stageB, c, 1), Finished(stageB, d, 2), Finished(stageB, b, 3),
            Finished(stageB, e, 4),
            new RaceResult { Stage = stageB, Driver = a, Status = ResultStatus.DNF, Points = 0 });

        await db.SaveChangesAsync();
    }

    private static async Task<AppUser> CreateUserAsync(UserManager<AppUser> userManager, string login, string role)
    {
        var user = new AppUser { UserName = login };
        var result = await userManager.CreateAsync(user, DemoPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Cannot create demo user '{login}': {string.Join("; ", result.Errors.Select(e => e.Description))}");
        await userManager.AddToRoleAsync(user, role);
        return user;
    }

    private static Championship NewChampionship(string name, AppUser owner) =>
        new() { Name = name, NormalizedName = NameNormalizer.Normalize(name), OwnerId = owner.Id };

    private static Team NewTeam(string name, string country, Championship championship, AppUser user) =>
        new()
        {
            Name = name, NormalizedName = NameNormalizer.Normalize(name), Country = country,
            Championship = championship, UserId = user.Id,
        };

    private static Driver NewDriver(string first, string last, int number, Team team, Championship championship) =>
        new()
        {
            FirstName = first, LastName = last, Country = team.Country, StartNumber = number,
            Team = team, Championship = championship,
        };

    private static Stage NewStage(string name, string track, DateOnly date, int duration, Championship championship) =>
        new()
        {
            Name = name, NormalizedName = NameNormalizer.Normalize(name), Track = track,
            Date = date, DurationMinutes = duration, Championship = championship,
        };

    private static RaceResult Finished(Stage stage, Driver driver, int position) =>
        new()
        {
            Stage = stage, Driver = driver, Status = ResultStatus.Finished, Position = position,
            Points = PointsCalculator.For(ResultStatus.Finished, position),
        };
}
