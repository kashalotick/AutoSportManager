using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Data.Repositories;
using AutoSportManager.Web.Domain;

namespace AutoSportManager.Web.Services;

public interface IAccountService
{
    Task<ServiceResult> RegisterTeamAsync(TeamRegistration input);
    Task<ServiceResult> RegisterAdminAsync(AdminRegistration input);
}

public class AccountService(
    IUserRepository users,
    IChampionshipRepository championships,
    ITeamRepository teams) : IAccountService
{
    public async Task<ServiceResult> RegisterTeamAsync(TeamRegistration input)
    {
        var errors = new Dictionary<string, string>();
        var teamName = input.TeamName?.Trim() ?? "";
        var country = input.Country?.Trim() ?? "";

        if (teamName.Length == 0)
            errors["TeamName"] = "Team name is required.";
        if (country.Length == 0)
            errors["Country"] = "Country is required.";

        var championship = await championships.GetByIdAsync(input.ChampionshipId);
        if (championship == null)
            errors["ChampionshipId"] = "Championship not found.";
        else if (teamName.Length > 0 &&
                 await teams.NameExistsAsync(championship.Id, NameNormalizer.Normalize(teamName)))
            errors["TeamName"] = "A team with this name already exists in the championship.";

        await CheckLoginAndPasswordAsync(input.Login, input.Password, errors);

        if (errors.Count > 0)
            return ServiceResult.Invalid(errors);

        var team = new Team
        {
            Name = teamName,
            NormalizedName = NameNormalizer.Normalize(teamName),
            Country = country,
            ChampionshipId = championship!.Id,
        };
        await users.CreateTeamAccountAsync(input.Login, input.Password, team);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> RegisterAdminAsync(AdminRegistration input)
    {
        var errors = new Dictionary<string, string>();
        await CheckLoginAndPasswordAsync(input.Login, input.Password, errors);

        if (errors.Count > 0)
            return ServiceResult.Invalid(errors);

        await users.CreateAdminAsync(input.Login, input.Password);
        return ServiceResult.Ok();
    }

    private async Task CheckLoginAndPasswordAsync(string? login, string? password, Dictionary<string, string> errors)
    {
        if (!LoginRules.IsValidLogin(login))
            errors["Login"] = $"Login must be {LoginRules.MinLength}–{LoginRules.MaxLength} characters: " +
                              "Latin letters, digits, \"_\", \"-\", \".\".";
        else if (await users.LoginExistsAsync(login!))
            errors["Login"] = "This login is already taken.";

        if (!LoginRules.IsValidPassword(password))
            errors["Password"] = $"Password must be at least {LoginRules.MinPasswordLength} characters.";
    }
}
