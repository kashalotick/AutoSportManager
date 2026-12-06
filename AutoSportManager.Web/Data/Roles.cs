namespace AutoSportManager.Web.Data;

/// <summary>Role names. Every account has exactly one role.</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Team = "Team";

    public static readonly string[] All = [Admin, Team];
}
