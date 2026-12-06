using AutoSportManager.Web.Data;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.Web.Services;

public interface IResultService
{
    /// <summary>Results of the stage with drivers, sorted by <see cref="StageResultsSorter"/>.</summary>
    Task<IReadOnlyList<RaceResult>> GetForStageAsync(int stageId);

    Task<ServiceResult> SaveAsync(string adminId, int stageId, IReadOnlyList<ResultEntry> entries);
}

/// <summary>FR-7.</summary>
public class ResultService(AppDbContext db) : IResultService
{
    public Task<IReadOnlyList<RaceResult>> GetForStageAsync(int stageId)
    {
        // TODO
        throw new NotImplementedException();
    }

    public Task<ServiceResult> SaveAsync(string adminId, int stageId, IReadOnlyList<ResultEntry> entries)
    {
        // TODO:
        //  - stage exists (NotFound); stage.Championship.OwnerId == adminId (Forbidden)
        //  - ResultsValidator.Validate(entries, ids of the championship's drivers);
        //    errors -> ServiceResult.Invalid, nothing changes in the database
        //  - in one transaction: delete old results of the stage, add new ones
        //    with Points = PointsCalculator.For(status, position)
        throw new NotImplementedException();
    }
}
