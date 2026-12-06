using AutoSportManager.UnitTests.Helpers;
using AutoSportManager.Web.Data;
using AutoSportManager.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.UnitTests.Services;

public class ChampionshipServiceTests
{
    [Fact]
    public async Task CreateAsync_ValidName_CreatesChampionshipOwnedByAdmin()
    {
        await using var t = await TestDb.CreateAsync();
        var adminId = await t.CreateUserAsync("admin3", Roles.Admin);
        var service = new ChampionshipService(t.Db);

        var result = await service.CreateAsync("Championship C", adminId);

        Assert.True(result.Succeeded);
        var saved = await t.Db.Championships.SingleAsync();
        Assert.Equal("Championship C", saved.Name);
        Assert.Equal(adminId, saved.OwnerId);
    }

    [Theory]
    [InlineData("abc")]                                                // 3 chars
    [InlineData("12345678901234567890123456789012345678901234567890")] // 50 chars
    public async Task CreateAsync_NameOnLengthBoundary_Succeeds(string name)
    {
        await using var t = await TestDb.CreateAsync();
        var adminId = await t.CreateUserAsync("admin3", Roles.Admin);
        var service = new ChampionshipService(t.Db);

        var result = await service.CreateAsync(name, adminId);

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ab")]                                                  // 2 chars
    [InlineData("123456789012345678901234567890123456789012345678901")] // 51 chars
    public async Task CreateAsync_NameOutOfLengthRange_ReturnsNameError(string name)
    {
        await using var t = await TestDb.CreateAsync();
        var adminId = await t.CreateUserAsync("admin3", Roles.Admin);
        var service = new ChampionshipService(t.Db);

        var result = await service.CreateAsync(name, adminId);

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Name"));
        Assert.Empty(t.Db.Championships);
    }

    [Fact]
    public async Task CreateAsync_NameExistsInOtherCase_ReturnsNameError()
    {
        await using var t = await TestDb.CreateAsync(seedDemoData: true);
        var adminId = await t.UserIdAsync("admin1");
        var service = new ChampionshipService(t.Db);

        var result = await service.CreateAsync("championship a", adminId);

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Name"));
        Assert.Equal(2, await t.Db.Championships.CountAsync());
    }

    [Fact]
    public async Task GetOwnedAsync_ReturnsOnlyChampionshipsOfThisAdmin()
    {
        await using var t = await TestDb.CreateAsync(seedDemoData: true);
        var admin1 = await t.UserIdAsync("admin1");
        var service = new ChampionshipService(t.Db);

        var owned = await service.GetOwnedAsync(admin1);

        var championship = Assert.Single(owned);
        Assert.Equal("Championship A", championship.Name);
    }

    [Fact]
    public async Task GetAsync_ReturnsStagesOrderedByDate()
    {
        await using var t = await TestDb.CreateAsync(seedDemoData: true);
        var service = new ChampionshipService(t.Db);
        var id = (await t.Db.Championships.SingleAsync(c => c.Name == "Championship A")).Id;

        var championship = await service.GetAsync(id);

        Assert.NotNull(championship);
        Assert.Equal(["Stage A", "Stage B"], championship.Stages.Select(s => s.Name));
    }

    [Fact]
    public async Task GetAsync_UnknownId_ReturnsNull()
    {
        await using var t = await TestDb.CreateAsync();
        var service = new ChampionshipService(t.Db);

        var championship = await service.GetAsync(12345);

        Assert.Null(championship);
    }
}
