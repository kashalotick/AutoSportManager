using AutoSportManager.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Data.Repositories;

public interface IDriverRepository
{
    Task<Driver?> GetByIdAsync(int id);

    Task<List<Driver>> GetByChampionshipAsync(int championshipId);

    Task<List<Driver>> GetWithResultsAsync(int championshipId);

    Task<bool> RaceNumberExistsAsync(int championshipId, int raceNumber, int? exceptDriverId);

    Task<bool> HasResultsAsync(int driverId);

    Task AddAsync(Driver driver);
    Task UpdateAsync(Driver driver);
    Task DeleteAsync(Driver driver);
}

public class DriverRepository(AppDbContext db) : IDriverRepository
{
    public Task<Driver?> GetByIdAsync(int id) =>
        db.Drivers.Include(d => d.Team).FirstOrDefaultAsync(d => d.Id == id);

    public Task<List<Driver>> GetByChampionshipAsync(int championshipId) =>
        db.Drivers
            .Where(d => d.ChampionshipId == championshipId)
            .Include(d => d.Team)
            .OrderBy(d => d.RaceNumber)
            .ToListAsync();

    public Task<List<Driver>> GetWithResultsAsync(int championshipId) =>
        db.Drivers
            .Where(d => d.ChampionshipId == championshipId)
            .Include(d => d.Results)
            .ToListAsync();

    public Task<bool> RaceNumberExistsAsync(int championshipId, int raceNumber, int? exceptDriverId) =>
        db.Drivers.AnyAsync(d =>
            d.ChampionshipId == championshipId && d.RaceNumber == raceNumber && d.Id != exceptDriverId);

    public Task<bool> HasResultsAsync(int driverId) =>
        db.RaceResults.AnyAsync(r => r.DriverId == driverId);

    public async Task AddAsync(Driver driver)
    {
        db.Drivers.Add(driver);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Driver driver)
    {
        if (db.Entry(driver).State == EntityState.Detached)
            db.Drivers.Update(driver);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Driver driver)
    {
        db.Drivers.Remove(driver);
        await db.SaveChangesAsync();
    }
}
