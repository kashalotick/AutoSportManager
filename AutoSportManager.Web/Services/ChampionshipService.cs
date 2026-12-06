using AutoSportManager.Web.Data;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Services;

public interface IChampionshipService
{
    Task<List<Championship>> GetAllAsync();
    Task<List<Championship>> GetOwnedAsync(string ownerId);

    Task<Championship?> GetAsync(int id);

    Task<ServiceResult> CreateAsync(string name, string ownerId);
}

public class ChampionshipService(AppDbContext db) : IChampionshipService
{
    public const int MinNameLength = 3;
    public const int MaxNameLength = 50;

    public Task<List<Championship>> GetAllAsync() =>
        db.Championships.OrderBy(c => c.Name).ToListAsync();

    public Task<List<Championship>> GetOwnedAsync(string ownerId) =>
        db.Championships.Where(c => c.OwnerId == ownerId).OrderBy(c => c.Name).ToListAsync();

    public Task<Championship?> GetAsync(int id) =>
        db.Championships
            .Include(c => c.Stages.OrderBy(s => s.Date))
            .Include(c => c.Teams.OrderBy(t => t.Name))
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<ServiceResult> CreateAsync(string name, string ownerId)
    {
        name = name?.Trim() ?? "";
        if (name.Length is < MinNameLength or > MaxNameLength)
            return ServiceResult.Invalid("Name", $"Name must be {MinNameLength}–{MaxNameLength} characters.");

        var normalized = NameNormalizer.Normalize(name);
        if (await db.Championships.AnyAsync(c => c.NormalizedName == normalized))
            return ServiceResult.Invalid("Name", "A championship with this name already exists.");

        db.Championships.Add(new Championship { Name = name, NormalizedName = normalized, OwnerId = ownerId });
        await db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
