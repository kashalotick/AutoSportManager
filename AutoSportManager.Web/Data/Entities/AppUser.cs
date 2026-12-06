using Microsoft.AspNetCore.Identity;

namespace AutoSportManager.Web.Data.Entities;

public class AppUser : IdentityUser
{
    public Team? Team { get; set; }

    public List<Championship> OwnedChampionships { get; set; } = [];
}
