using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.Web.Services;

public interface IStageService
{
    Task<Stage?> GetAsync(int id);

    Task<ServiceResult> CreateAsync(string adminId, int championshipId, StageInput input);
    Task<ServiceResult> UpdateAsync(string adminId, int stageId, StageInput input);
    Task<ServiceResult> DeleteAsync(string adminId, int stageId);
}

public class StageService(IStageRepository stages, IChampionshipRepository championships) : IStageService
{
    public const int MinDuration = 10;
    public const int MaxDuration = 1440;

    public Task<Stage?> GetAsync(int id) => stages.GetByIdAsync(id);

    public async Task<ServiceResult> CreateAsync(string adminId, int championshipId, StageInput input)
    {
        var championship = await championships.GetByIdAsync(championshipId);
        if (championship == null)
            return ServiceResult.NotFound();
        if (championship.OwnerId != adminId)
            return ServiceResult.Forbidden();

        var errors = await ValidateAsync(input, championshipId, exceptStageId: null);
        if (errors.Count > 0)
            return ServiceResult.Invalid(errors);

        var stage = new Stage { ChampionshipId = championshipId };
        Apply(input, stage);
        await stages.AddAsync(stage);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(string adminId, int stageId, StageInput input)
    {
        var stage = await stages.GetByIdAsync(stageId);
        if (stage == null)
            return ServiceResult.NotFound();
        if (stage.Championship?.OwnerId != adminId)
            return ServiceResult.Forbidden();

        var errors = await ValidateAsync(input, stage.ChampionshipId, exceptStageId: stage.Id);
        if (errors.Count > 0)
            return ServiceResult.Invalid(errors);

        Apply(input, stage);
        await stages.UpdateAsync(stage);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(string adminId, int stageId)
    {
        var stage = await stages.GetByIdAsync(stageId);
        if (stage == null)
            return ServiceResult.NotFound();
        if (stage.Championship?.OwnerId != adminId)
            return ServiceResult.Forbidden();

        if (await stages.HasResultsAsync(stage.Id))
            return ServiceResult.Invalid("", "The stage has results and cannot be deleted.");

        await stages.DeleteAsync(stage);
        return ServiceResult.Ok();
    }

    private async Task<Dictionary<string, string>> ValidateAsync(StageInput input, int championshipId, int? exceptStageId)
    {
        var errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(input.Name))
            errors["Name"] = "Name is required.";
        else if (await stages.NameExistsAsync(championshipId, NameNormalizer.Normalize(input.Name), exceptStageId))
            errors["Name"] = "A stage with this name already exists in the championship.";

        if (string.IsNullOrWhiteSpace(input.Track))
            errors["Track"] = "Track is required.";

        if (input.DurationMinutes is < MinDuration or > MaxDuration)
            errors["DurationMinutes"] = $"Duration must be {MinDuration}–{MaxDuration} minutes.";

        if (await stages.DateExistsAsync(championshipId, input.Date, exceptStageId))
            errors["Date"] = "The championship already has a stage on this date.";

        return errors;
    }

    private static void Apply(StageInput input, Stage stage)
    {
        stage.Name = input.Name.Trim();
        stage.NormalizedName = NameNormalizer.Normalize(input.Name);
        stage.Track = input.Track.Trim();
        stage.Date = input.Date;
        stage.DurationMinutes = input.DurationMinutes;
    }
}
