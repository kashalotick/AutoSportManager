namespace AutoSportManager.Web.Domain;

/// <summary>
/// Case-insensitive uniqueness (championship, team and stage names) is enforced by storing
/// an upper-cased copy of the name next to it and putting a unique index on that copy.
/// This works the same on any database, unlike database-specific collations.
/// </summary>
public static class NameNormalizer
{
    public static string Normalize(string name) => name.Trim().ToUpperInvariant();
}
