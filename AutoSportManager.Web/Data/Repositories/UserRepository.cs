using AutoSportManager.Web.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace AutoSportManager.Web.Data.Repositories;

public interface IUserRepository
{
    Task<bool> LoginExistsAsync(string login);

    Task CreateTeamAccountAsync(string login, string password, Team team);

    Task CreateAdminAsync(string login, string password);
}

public class UserRepository(AppDbContext db, UserManager<AppUser> userManager) : IUserRepository
{
    public async Task<bool> LoginExistsAsync(string login) =>
        await userManager.FindByNameAsync(login) != null;

    public async Task CreateTeamAccountAsync(string login, string password, Team team)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();

        var user = await CreateUserAsync(login, password, Roles.Team);
        team.UserId = user.Id;
        db.Teams.Add(team);
        await db.SaveChangesAsync();

        await transaction.CommitAsync();
    }

    public async Task CreateAdminAsync(string login, string password) =>
        await CreateUserAsync(login, password, Roles.Admin);

    private async Task<AppUser> CreateUserAsync(string login, string password, string role)
    {
        var user = new AppUser { UserName = login };
        EnsureSucceeded(await userManager.CreateAsync(user, password));
        EnsureSucceeded(await userManager.AddToRoleAsync(user, role));
        return user;
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
