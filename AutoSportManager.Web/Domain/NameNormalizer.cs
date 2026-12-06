namespace AutoSportManager.Web.Domain;


public static class NameNormalizer
{
    public static string Normalize(string name) => name.Trim().ToUpperInvariant();
}
