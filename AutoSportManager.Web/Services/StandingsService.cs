using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.Web.Services;

public interface IStandingsService
{
    Task<IReadOnlyList<StandingRow>> GetDriverStandingsAsync(int championshipId);
    Task<IReadOnlyList<StandingRow>> GetTeamStandingsAsync(int championshipId);
}

public class StandingsService(IDriverRepository drivers, ITeamRepository teams) : IStandingsService
{
    public async Task<IReadOnlyList<StandingRow>> GetDriverStandingsAsync(int championshipId) =>
        StandingsCalculator.ForDrivers(await drivers.GetWithResultsAsync(championshipId));

    public async Task<IReadOnlyList<StandingRow>> GetTeamStandingsAsync(int championshipId) =>
        StandingsCalculator.ForTeams(await teams.GetWithResultsAsync(championshipId));
}
