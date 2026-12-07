using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Services;
using Moq;

namespace AutoSportManager.UnitTests.Services;

public class ChampionshipServiceTests
{
    private const string AdminId = "admin-id";

    private readonly Mock<IChampionshipRepository> _championships = new();
    private readonly ChampionshipService _service;

    public ChampionshipServiceTests()
    {
        _service = new ChampionshipService(_championships.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidName_AddsChampionshipOwnedByAdmin()
    {
        _championships.Setup(r => r.NameExistsAsync("CHAMPIONSHIP C")).ReturnsAsync(false);
        var result = await _service.CreateAsync("  Championship C ", AdminId);
        Assert.True(result.Succeeded);
        _championships.Verify(r => r.AddAsync(It.Is<Championship>(c =>
            c.Name == "Championship C" && c.NormalizedName == "CHAMPIONSHIP C" && c.OwnerId == AdminId)), Times.Once);
    }

    [Theory]
    [InlineData("abc")]                                                // 3 chars
    [InlineData("12345678901234567890123456789012345678901234567890")] // 50 chars
    public async Task CreateAsync_NameOnLengthBoundary_Succeeds(string name)
    {
        var result = await _service.CreateAsync(name, AdminId);

        Assert.True(result.Succeeded);
        _championships.Verify(r => r.AddAsync(It.IsAny<Championship>()), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ab")]                                                  // 2 chars
    [InlineData("123456789012345678901234567890123456789012345678901")] // 51 chars
    public async Task CreateAsync_NameOutOfLengthRange_ReturnsNameError(string name)
    {
        var result = await _service.CreateAsync(name, AdminId);

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Name"));
        _championships.Verify(r => r.AddAsync(It.IsAny<Championship>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NameExistsInOtherCase_ReturnsNameError()
    {
        _championships.Setup(r => r.NameExistsAsync("CHAMPIONSHIP A")).ReturnsAsync(true);

        var result = await _service.CreateAsync("championship a", AdminId);

        Assert.Equal(ServiceStatus.Invalid, result.Status);
        Assert.True(result.Errors.ContainsKey("Name"));
        _championships.Verify(r => r.AddAsync(It.IsAny<Championship>()), Times.Never);
    }

    [Fact]
    public async Task GetOwnedAsync_ReturnsChampionshipsFromRepository()
    {
        var owned = new List<Championship> { new() { Name = "Championship A", OwnerId = AdminId } };
        _championships.Setup(r => r.GetByOwnerAsync(AdminId)).ReturnsAsync(owned);

        var result = await _service.GetOwnedAsync(AdminId);

        Assert.Same(owned, result);
    }

    [Fact]
    public async Task GetAsync_UnknownId_ReturnsNull()
    {
        _championships.Setup(r => r.GetWithStagesAndTeamsAsync(12345)).ReturnsAsync((Championship?)null);

        var result = await _service.GetAsync(12345);

        Assert.Null(result);
    }
}
