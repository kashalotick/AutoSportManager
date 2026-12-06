using AutoSportManager.Web.Data;
using AutoSportManager.Web.Data.Entities;

namespace AutoSportManager.Web.Services;

public interface IStageService
{
    Task<Stage?> GetAsync(int id);

    Task<ServiceResult> CreateAsync(string adminId, int championshipId, StageInput input);
    Task<ServiceResult> UpdateAsync(string adminId, int stageId, StageInput input);
    Task<ServiceResult> DeleteAsync(string adminId, int stageId);
}

/// <summary>FR-6. adminId is the current "Admin" account.</summary>
public class StageService(AppDbContext db) : IStageService
{
    public const int MinDuration = 10;
    public const int MaxDuration = 1440;

    public Task<Stage?> GetAsync(int id)
    {
        // TODO
        throw new NotImplementedException();
    }

    public Task<ServiceResult> CreateAsync(string adminId, int championshipId, StageInput input)
    {
        // TODO:
        //  - championship exists (NotFound) and championship.OwnerId == adminId (Forbidden)
        //  - required Name, Track
        //  - DurationMinutes in 10..1440                                  -> "DurationMinutes"
        //  - name unique within the championship (NameNormalizer)          -> "Name"
        //  - no other stage of the championship on the same Date          -> "Date"
        throw new NotImplementedException();
    }

    public Task<ServiceResult> UpdateAsync(string adminId, int stageId, StageInput input)
    {
        // TODO: same as Create; the stage itself is not a conflict for name/date
        throw new NotImplementedException();
    }

    public Task<ServiceResult> DeleteAsync(string adminId, int stageId)
    {
        // TODO: NotFound / Forbidden; stage with results -> Invalid("", "...")
        throw new NotImplementedException();
    }
}
