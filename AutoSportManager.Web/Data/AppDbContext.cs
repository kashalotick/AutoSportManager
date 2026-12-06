using AutoSportManager.Web.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AutoSportManager.Web.Data;

/// <summary>
/// EF Core database context. Inherits Identity's tables (users, roles, user-roles, ...)
/// and adds the domain tables. Each DbSet is one table.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Championship> Championships => Set<Championship>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Stage> Stages => Set<Stage>();
    public DbSet<RaceResult> RaceResults => Set<RaceResult>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Identity tables

        builder.Entity<Championship>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(50);
            e.Property(c => c.NormalizedName).HasMaxLength(50);
            e.HasIndex(c => c.NormalizedName).IsUnique();
            e.HasOne(c => c.Owner)
                .WithMany(u => u.OwnedChampionships)
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Team>(e =>
        {
            e.Property(t => t.Name).HasMaxLength(100);
            e.Property(t => t.NormalizedName).HasMaxLength(100);
            e.Property(t => t.Country).HasMaxLength(100);
            e.HasIndex(t => new { t.ChampionshipId, t.NormalizedName }).IsUnique();
            e.HasIndex(t => t.UserId).IsUnique(); // one account = one team
            e.HasOne(t => t.Championship)
                .WithMany(c => c.Teams)
                .HasForeignKey(t => t.ChampionshipId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.User)
                .WithOne(u => u.Team)
                .HasForeignKey<Team>(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Driver>(e =>
        {
            e.Property(d => d.FirstName).HasMaxLength(100);
            e.Property(d => d.LastName).HasMaxLength(100);
            e.Property(d => d.Country).HasMaxLength(100);
            e.HasIndex(d => new { d.ChampionshipId, d.StartNumber }).IsUnique();
            e.HasOne(d => d.Team)
                .WithMany(t => t.Drivers)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.Championship)
                .WithMany()
                .HasForeignKey(d => d.ChampionshipId)
                .OnDelete(DeleteBehavior.Restrict);
            e.Ignore(d => d.FullName);
        });

        builder.Entity<Stage>(e =>
        {
            e.Property(s => s.Name).HasMaxLength(100);
            e.Property(s => s.NormalizedName).HasMaxLength(100);
            e.Property(s => s.Track).HasMaxLength(100);
            e.HasIndex(s => new { s.ChampionshipId, s.NormalizedName }).IsUnique();
            e.HasIndex(s => new { s.ChampionshipId, s.Date }).IsUnique(); // one stage per day
            e.HasOne(s => s.Championship)
                .WithMany(c => c.Stages)
                .HasForeignKey(s => s.ChampionshipId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RaceResult>(e =>
        {
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(10);
            e.Property(r => r.DqReason).HasMaxLength(200);
            e.HasIndex(r => new { r.StageId, r.DriverId }).IsUnique();
            // Restrict: a stage or a driver that already has results cannot be deleted (FR-5, FR-6).
            e.HasOne(r => r.Stage)
                .WithMany(s => s.Results)
                .HasForeignKey(r => r.StageId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Driver)
                .WithMany(d => d.Results)
                .HasForeignKey(r => r.DriverId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
