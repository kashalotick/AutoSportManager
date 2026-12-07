using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;

namespace AutoSportManager.Web.Services;

public interface IDriverService
{
    Task<Team?> GetTeamOfUserAsync(string userId);

    Task<Driver?> GetAsync(int id);

    Task<List<Driver>> SearchAsync(int championshipId, string? query, int? teamId);

    Task<ServiceResult> CreateAsync(string userId, DriverInput input);
    Task<ServiceResult> UpdateAsync(string userId, int driverId, DriverInput input);
    Task<ServiceResult> DeleteAsync(string userId, int driverId);
}

public class DriverService(IDriverRepository drivers, ITeamRepository teams) : IDriverService
{
    public const int MinRaceNumber = 1;
    public const int MaxRaceNumber = 999;

    public Task<Team?> GetTeamOfUserAsync(string userId) => teams.GetByUserAsync(userId);

    public Task<Driver?> GetAsync(int id) => drivers.GetByIdAsync(id);

    public async Task<List<Driver>> SearchAsync(int championshipId, string? query, int? teamId)
    {
        IEnumerable<Driver> result = await drivers.GetByChampionshipAsync(championshipId);

        if (teamId.HasValue)
            result = result.Where(d => d.TeamId == teamId.Value);

        var text = query?.Trim();
        if (!string.IsNullOrEmpty(text))
            result = result.Where(d =>
                d.FirstName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                d.LastName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                d.FullName.Contains(text, StringComparison.OrdinalIgnoreCase));

        return result.ToList();
    }

    public async Task<ServiceResult> CreateAsync(string userId, DriverInput input)
    {
        var team = await teams.GetByUserAsync(userId);
        if (team == null)
            return ServiceResult.Forbidden();

        var errors = await ValidateAsync(input, team.ChampionshipId, exceptDriverId: null);
        if (errors.Count > 0)
            return ServiceResult.Invalid(errors);

        var driver = new Driver { TeamId = team.Id, ChampionshipId = team.ChampionshipId };
        Apply(input, driver);
        await drivers.AddAsync(driver);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(string userId, int driverId, DriverInput input)
    {
        var driver = await drivers.GetByIdAsync(driverId);
        if (driver == null)
            return ServiceResult.NotFound();
        if (driver.Team?.UserId != userId)
            return ServiceResult.Forbidden();

        var errors = await ValidateAsync(input, driver.ChampionshipId, exceptDriverId: driver.Id);
        if (errors.Count > 0)
            return ServiceResult.Invalid(errors);

        Apply(input, driver);
        await drivers.UpdateAsync(driver);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(string userId, int driverId)
    {
        var driver = await drivers.GetByIdAsync(driverId);
        if (driver == null)
            return ServiceResult.NotFound();
        if (driver.Team?.UserId != userId)
            return ServiceResult.Forbidden();

        if (await drivers.HasResultsAsync(driver.Id))
            return ServiceResult.Invalid("", "The driver has stage results and cannot be deleted.");

        await drivers.DeleteAsync(driver);
        return ServiceResult.Ok();
    }

    private async Task<Dictionary<string, string>> ValidateAsync(DriverInput input, int championshipId, int? exceptDriverId)
    {
        var errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(input.FirstName))
            errors["FirstName"] = "First name is required.";
        if (string.IsNullOrWhiteSpace(input.LastName))
            errors["LastName"] = "Last name is required.";
        if (string.IsNullOrWhiteSpace(input.Country))
            errors["Country"] = "Country is required.";

        if (input.RaceNumber is < MinRaceNumber or > MaxRaceNumber)
            errors["RaceNumber"] = $"Race number must be {MinRaceNumber}–{MaxRaceNumber}.";
        else if (await drivers.RaceNumberExistsAsync(championshipId, input.RaceNumber, exceptDriverId))
            errors["RaceNumber"] = "This race number is already taken in the championship.";

        return errors;
    }

    private static void Apply(DriverInput input, Driver driver)
    {
        driver.FirstName = input.FirstName.Trim();
        driver.LastName = input.LastName.Trim();
        driver.Country = input.Country.Trim();
        driver.RaceNumber = input.RaceNumber;
    }
}
