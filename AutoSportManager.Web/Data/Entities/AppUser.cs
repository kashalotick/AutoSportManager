using Microsoft.AspNetCore.Identity;

namespace AutoSportManager.Web.Data.Entities;

/// <summary>
/// User account (ASP.NET Core Identity). The login is stored in <see cref="IdentityUser.UserName"/>,
/// the salted password hash in <see cref="IdentityUser.PasswordHash"/>.
/// The role ("Admin" or "Team") is kept in Identity's role tables.
/// </summary>
public class AppUser : IdentityUser
{
    /// <summary>The team this account represents (only for the "Team" role).</summary>
    public Team? Team { get; set; }

    /// <summary>Championships this account owns (only for the "Admin" role).</summary>
    public List<Championship> OwnedChampionships { get; set; } = [];
}
