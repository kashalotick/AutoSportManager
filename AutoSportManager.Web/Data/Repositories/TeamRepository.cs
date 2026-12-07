using AutoSportManager.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Data.Repositories;

public interface ITeamRepository
{
    Task<Team?> GetByUserAsync(string userId);

    Task<List<Team>> GetByChampionshipAsync(int championshipId);

    Task<List<Team>> GetWithResultsAsync(int championshipId);

    Task<bool> NameExistsAsync(int championshipId, string normalizedName);
}

public class TeamRepository(AppDbContext db) : ITeamRepository
{
    public Task<Team?> GetByUserAsync(string userId) =>
        db.Teams.Include(t => t.Championship).FirstOrDefaultAsync(t => t.UserId == userId);

    public Task<List<Team>> GetByChampionshipAsync(int championshipId) =>
        db.Teams.Where(t => t.ChampionshipId == championshipId).OrderBy(t => t.Name).ToListAsync();

    public Task<List<Team>> GetWithResultsAsync(int championshipId) =>
        db.Teams
            .Where(t => t.ChampionshipId == championshipId)
            .Include(t => t.Drivers).ThenInclude(d => d.Results)
            .ToListAsync();

    public Task<bool> NameExistsAsync(int championshipId, string normalizedName) =>
        db.Teams.AnyAsync(t => t.ChampionshipId == championshipId && t.NormalizedName == normalizedName);
}
