namespace AutoSportManager.Web.Domain;

/// <summary>FR-1, FR-2: login is 3–30 characters: Latin letters, digits, "_", "-", ".".</summary>
public static class LoginRules
{
    public const int MinLength = 3;
    public const int MaxLength = 30;
    public const int MinPasswordLength = 8;

    public static bool IsValidLogin(string? login)
    {
        if (string.IsNullOrWhiteSpace(login)) return false;
        if (login.Length < MinLength || login.Length > MaxLength) return false;
        foreach (var c in login)
        {
            if (!char.IsAscii(c)) return false;
            if (!char.IsLetterOrDigit(c))
            {
                if (c != '_' && c != '-' && c != '.') return false;
            }
        }

        return true;
    }

    public static bool IsValidPassword(string? password)
    {
        if (password is null)
            return false;
        if (password.Length < MinPasswordLength)
            return false;

        return true;
    }
}