using AutoSportManager.Web.Data;
using AutoSportManager.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Services;

public interface IStandingsService
{
    Task<IReadOnlyList<StandingRow>> GetDriverStandingsAsync(int championshipId);
    Task<IReadOnlyList<StandingRow>> GetTeamStandingsAsync(int championshipId);
}

public class StandingsService(AppDbContext db) : IStandingsService
{
    public Task<IReadOnlyList<StandingRow>> GetDriverStandingsAsync(int championshipId)
    {
        var drivers = db.Drivers.Where(d => d.ChampionshipId == championshipId).Include(d => d.Results);
        var standings = StandingsCalculator.ForDrivers(drivers);
        return Task.FromResult(standings);
    }

    public Task<IReadOnlyList<StandingRow>> GetTeamStandingsAsync(int championshipId)
    {
        var teams = db.Teams.Where(t => t.ChampionshipId == championshipId).Include(t => t.Drivers).ThenInclude(d => d.Results);
        var standings = StandingsCalculator.ForTeams(teams);
        return Task.FromResult(standings);
    }
}
