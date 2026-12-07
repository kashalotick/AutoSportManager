using AutoSportManager.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Data.Repositories;

public interface IResultRepository
{
    Task<List<RaceResult>> GetByStageAsync(int stageId);

    Task ReplaceForStageAsync(int stageId, IReadOnlyList<RaceResult> results);
}

public class ResultRepository(AppDbContext db) : IResultRepository
{
    public Task<List<RaceResult>> GetByStageAsync(int stageId) =>
        db.RaceResults
            .Where(r => r.StageId == stageId)
            .Include(r => r.Driver).ThenInclude(d => d!.Team)
            .ToListAsync();

    public async Task ReplaceForStageAsync(int stageId, IReadOnlyList<RaceResult> results)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var old = await db.RaceResults.Where(r => r.StageId == stageId).ToListAsync();
        db.RaceResults.RemoveRange(old);
        await db.SaveChangesAsync();

        db.RaceResults.AddRange(results);
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
    }
}
