using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.Web.Services;

public interface IResultService
{
    Task<IReadOnlyList<RaceResult>> GetForStageAsync(int stageId);

    Task<ServiceResult> SaveAsync(string adminId, int stageId, IReadOnlyList<ResultEntry> entries);
}

public class ResultService(
    IStageRepository stages,
    IDriverRepository drivers,
    IResultRepository results) : IResultService
{
    public async Task<IReadOnlyList<RaceResult>> GetForStageAsync(int stageId) =>
        StageResultsSorter.Sort(await results.GetByStageAsync(stageId));

    public async Task<ServiceResult> SaveAsync(string adminId, int stageId, IReadOnlyList<ResultEntry> entries)
    {
        var stage = await stages.GetByIdAsync(stageId);
        if (stage == null)
            return ServiceResult.NotFound();
        if (stage.Championship?.OwnerId != adminId)
            return ServiceResult.Forbidden();

        var championshipDrivers = await drivers.GetByChampionshipAsync(stage.ChampionshipId);
        var driverIds = championshipDrivers.Select(d => d.Id).ToHashSet();

        var errors = ResultsValidator.Validate(entries, driverIds);
        if (errors.Count > 0)
            return ServiceResult.Invalid("", string.Join(" ", errors));

        var newResults = entries.Select(e => new RaceResult
        {
            StageId = stageId,
            DriverId = e.DriverId,
            Status = e.Status,
            Position = e.Position,
            Points = PointsCalculator.For(e.Status, e.Position),
            DqReason = e.Status == ResultStatus.DQ ? e.DqReason!.Trim() : null,
        }).ToList();

        await results.ReplaceForStageAsync(stageId, newResults);
        return ServiceResult.Ok();
    }
}
