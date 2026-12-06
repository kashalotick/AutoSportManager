using AutoSportManager.Web.Data;
using AutoSportManager.Web.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace AutoSportManager.Web.Services;

public interface IAccountService
{
    Task<ServiceResult> RegisterTeamAsync(TeamRegistration input);
    Task<ServiceResult> RegisterAdminAsync(AdminRegistration input);
}

public class AccountService(AppDbContext db, UserManager<AppUser> userManager) : IAccountService
{
    public Task<ServiceResult> RegisterTeamAsync(TeamRegistration input)
    {
        // TODO:
        //  - required fields (TeamName, Country)
        //  - championship exists
        //  - LoginRules.IsValidLogin / IsValidPassword          -> errors on "Login" / "Password"
        //  - login unique, case-insensitive: userManager.FindByNameAsync(login) != null -> "Login"
        //  - team name unique within the championship (NameNormalizer)                  -> "TeamName"
        //  - create user (userManager.CreateAsync(user, password)), add role Roles.Team,
        //    create Team bound to the user and championship.
        //    User + team should be saved together: db.Database.BeginTransactionAsync()
        throw new NotImplementedException();
    }

    public Task<ServiceResult> RegisterAdminAsync(AdminRegistration input)
    {
        // TODO: login format + uniqueness, password length, create user with role Roles.Admin
        throw new NotImplementedException();
    }
}
