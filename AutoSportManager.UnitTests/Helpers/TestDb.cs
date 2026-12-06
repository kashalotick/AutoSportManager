using AutoSportManager.Web.Data;
using AutoSportManager.Web.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AutoSportManager.UnitTests.Helpers;

public sealed class TestDb : IAsyncDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ServiceProvider _provider;
    private readonly AsyncServiceScope _scope;

    public AppDbContext Db { get; }
    public UserManager<AppUser> UserManager { get; }

    private TestDb(SqliteConnection connection, ServiceProvider provider)
    {
        _connection = connection;
        _provider = provider;
        _scope = provider.CreateAsyncScope();
        Db = _scope.ServiceProvider.GetRequiredService<AppDbContext>();
        UserManager = _scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    }

    public static async Task<TestDb> CreateAsync(bool seedDemoData = false)
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(connection));
        services.AddIdentityCore<AppUser>(IdentitySetup.Configure)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        var testDb = new TestDb(connection, services.BuildServiceProvider());
        await testDb.Db.Database.EnsureCreatedAsync();

        var roleManager = testDb._scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles.All)
            await roleManager.CreateAsync(new IdentityRole(role));

        if (seedDemoData)
        {
            await DemoDataSeeder.SeedAsync(testDb.Db, testDb.UserManager);
            testDb.Db.ChangeTracker.Clear();
        }

        return testDb;
    }

    public async Task<string> CreateUserAsync(string login, string role)
    {
        var user = new AppUser { UserName = login };
        await UserManager.CreateAsync(user, DemoDataSeeder.Password);
        await UserManager.AddToRoleAsync(user, role);
        return user.Id;
    }

    public async Task<string> UserIdAsync(string login) =>
        (await UserManager.FindByNameAsync(login))!.Id;

    public async ValueTask DisposeAsync()
    {
        await _scope.DisposeAsync();
        await _provider.DisposeAsync();
        await _connection.DisposeAsync();
    }
}
