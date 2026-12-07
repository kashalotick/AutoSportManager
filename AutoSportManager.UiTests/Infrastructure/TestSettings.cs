using Microsoft.Extensions.Configuration;

namespace AutoSportManager.UiTests.Infrastructure;

public class WebAppSettings
{
    public string ProjectDir { get; init; } = "";
    public string Configuration { get; init; } = "";
    public string TargetFramework { get; init; } = "";
    public int StartTimeoutSeconds { get; init; }

    public string FullProjectDir => Path.GetFullPath(Path.Combine(FindSolutionDir(), ProjectDir));

    public string DllPath => Path.Combine("bin", Configuration, TargetFramework, "AutoSportManager.Web.dll");

    private static string FindSolutionDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && dir.GetFiles("*.slnx").Length == 0)
            dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("Solution folder (*.slnx) not found.");
    }
}

public class BrowserSettings
{
    public bool Headless { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
}

public static class TestSettings
{
    private static readonly IConfiguration Configuration = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("testsettings.json")
        .AddEnvironmentVariables("UITEST_")
        .Build();

    public static WebAppSettings WebApp { get; } =
        Configuration.GetRequiredSection("WebApp").Get<WebAppSettings>()!;

    public static BrowserSettings Browser { get; } =
        Configuration.GetRequiredSection("Browser").Get<BrowserSettings>()!;
}
