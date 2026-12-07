using AutoSportManager.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Data.Repositories;

public interface IChampionshipRepository
{
    Task<List<Championship>> GetAllAsync();
    Task<List<Championship>> GetByOwnerAsync(string ownerId);
    Task<Championship?> GetByIdAsync(int id);

    Task<Championship?> GetWithStagesAndTeamsAsync(int id);

    Task<bool> NameExistsAsync(string normalizedName);
    Task AddAsync(Championship championship);
}

public class ChampionshipRepository(AppDbContext db) : IChampionshipRepository
{
    public Task<List<Championship>> GetAllAsync() =>
        db.Championships.OrderBy(c => c.Name).ToListAsync();

    public Task<List<Championship>> GetByOwnerAsync(string ownerId) =>
        db.Championships.Where(c => c.OwnerId == ownerId).OrderBy(c => c.Name).ToListAsync();

    public Task<Championship?> GetByIdAsync(int id) =>
        db.Championships.FirstOrDefaultAsync(c => c.Id == id);

    public Task<Championship?> GetWithStagesAndTeamsAsync(int id) =>
        db.Championships
            .Include(c => c.Stages.OrderBy(s => s.Date))
            .Include(c => c.Teams.OrderBy(t => t.Name))
            .FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> NameExistsAsync(string normalizedName) =>
        db.Championships.AnyAsync(c => c.NormalizedName == normalizedName);

    public async Task AddAsync(Championship championship)
    {
        db.Championships.Add(championship);
        await db.SaveChangesAsync();
    }
}
