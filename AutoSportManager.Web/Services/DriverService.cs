using AutoSportManager.Web.Data;
using AutoSportManager.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Services;

public interface IDriverService
{
    Task<Team?> GetTeamOfUserAsync(string userId);

    Task<Driver?> GetAsync(int id);

    /// <summary>FR-10: search by part of first/last name (case-insensitive) and/or filter by team.</summary>
    Task<List<Driver>> SearchAsync(int championshipId, string? query, int? teamId);

    Task<ServiceResult> CreateAsync(string userId, DriverInput input);
    Task<ServiceResult> UpdateAsync(string userId, int driverId, DriverInput input);
    Task<ServiceResult> DeleteAsync(string userId, int driverId);
}

public class DriverService(AppDbContext db) : IDriverService
{
    public const int MinRaceNumber = 1;
    public const int MaxRaceNumber = 999;

    public Task<Team?> GetTeamOfUserAsync(string userId)
    {
        return db.Teams.Include(t => t.Championship).FirstOrDefaultAsync(t => t.UserId == userId);
    }

    public Task<Driver?> GetAsync(int id)
    {
        return db.Drivers.Include(d => d.Team).ThenInclude(t => t.Championship).FirstOrDefaultAsync(d => d.Id == id);
    }

    public Task<List<Driver>> SearchAsync(int championshipId, string? query, int? teamId)
    {
        var res = db.Drivers.Where(d => d.ChampionshipId == championshipId).Where(d => d.TeamId == teamId);
        if (query != null)
        {
            res = res.Where(d =>
                EF.Functions.Like(d.FirstName.ToUpper(), $"%{query.ToUpper()}%") ||
                EF.Functions.Like(d.LastName.ToUpper(), $"%{query.ToUpper()}%"));
        }

        return res.ToListAsync();
    }

    public Task<ServiceResult> CreateAsync(string userId, DriverInput input)
    {
        // TODO:
        //  - the user has a team (else Forbidden)
        //  - required FirstName, LastName, Country
        //  - RaceNumber in 1..999                                   -> "RaceNumber"
        //  - RaceNumber unique within the team's championship        -> "RaceNumber"
        //  - set TeamId and ChampionshipId from the team, save
        throw new NotImplementedException();
    }

    public Task<ServiceResult> UpdateAsync(string userId, int driverId, DriverInput input)
    {
        // TODO: NotFound if no driver; Forbidden if driver.Team.UserId != userId;
        // same validation as Create (the driver's own number is not a conflict)
        throw new NotImplementedException();
    }

    public Task<ServiceResult> DeleteAsync(string userId, int driverId)
    {
        // TODO: NotFound / Forbidden as above; driver with results -> Invalid("", "...")
        throw new NotImplementedException();
    }
}