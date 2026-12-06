using Microsoft.AspNetCore.Identity;

namespace AutoSportManager.Web.Data;

/// <summary>Identity options shared by the app and the tests.</summary>
public static class IdentitySetup
{
    public static void Configure(IdentityOptions options)
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredUniqueChars = 1;

        options.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_-.";
        options.User.RequireUniqueEmail = false;

        options.SignIn.RequireConfirmedAccount = false;
    }
}
