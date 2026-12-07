using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.Web.Services;

public interface IChampionshipService
{
    Task<List<Championship>> GetAllAsync();
    Task<List<Championship>> GetOwnedAsync(string ownerId);

    Task<Championship?> GetAsync(int id);

    Task<ServiceResult> CreateAsync(string name, string ownerId);
}

public class ChampionshipService(IChampionshipRepository championships) : IChampionshipService
{
    public const int MinNameLength = 3;
    public const int MaxNameLength = 50;

    public Task<List<Championship>> GetAllAsync() => championships.GetAllAsync();

    public Task<List<Championship>> GetOwnedAsync(string ownerId) => championships.GetByOwnerAsync(ownerId);

    public Task<Championship?> GetAsync(int id) => championships.GetWithStagesAndTeamsAsync(id);

    public async Task<ServiceResult> CreateAsync(string name, string ownerId)
    {
        name = name?.Trim() ?? "";
        if (name.Length is < MinNameLength or > MaxNameLength)
            return ServiceResult.Invalid("Name", $"Name must be {MinNameLength}–{MaxNameLength} characters.");

        var normalized = NameNormalizer.Normalize(name);
        if (await championships.NameExistsAsync(normalized))
            return ServiceResult.Invalid("Name", "A championship with this name already exists.");

        var championship = new Championship { Name = name, NormalizedName = normalized, OwnerId = ownerId };
        await championships.AddAsync(championship);
        return ServiceResult.Ok(championship.Id);
    }
}
