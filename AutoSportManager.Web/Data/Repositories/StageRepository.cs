using AutoSportManager.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Data.Repositories;

public interface IStageRepository
{
    Task<Stage?> GetByIdAsync(int id);

    Task<bool> NameExistsAsync(int championshipId, string normalizedName, int? exceptStageId);

    Task<bool> DateExistsAsync(int championshipId, DateOnly date, int? exceptStageId);

    Task<bool> HasResultsAsync(int stageId);

    Task AddAsync(Stage stage);
    Task UpdateAsync(Stage stage);
    Task DeleteAsync(Stage stage);
}

public class StageRepository(AppDbContext db) : IStageRepository
{
    public Task<Stage?> GetByIdAsync(int id) =>
        db.Stages.Include(s => s.Championship).FirstOrDefaultAsync(s => s.Id == id);

    public Task<bool> NameExistsAsync(int championshipId, string normalizedName, int? exceptStageId) =>
        db.Stages.AnyAsync(s =>
            s.ChampionshipId == championshipId && s.NormalizedName == normalizedName && s.Id != exceptStageId);

    public Task<bool> DateExistsAsync(int championshipId, DateOnly date, int? exceptStageId) =>
        db.Stages.AnyAsync(s => s.ChampionshipId == championshipId && s.Date == date && s.Id != exceptStageId);

    public Task<bool> HasResultsAsync(int stageId) =>
        db.RaceResults.AnyAsync(r => r.StageId == stageId);

    public async Task AddAsync(Stage stage)
    {
        db.Stages.Add(stage);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Stage stage)
    {
        if (db.Entry(stage).State == EntityState.Detached)
            db.Stages.Update(stage);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Stage stage)
    {
        db.Stages.Remove(stage);
        await db.SaveChangesAsync();
    }
}
