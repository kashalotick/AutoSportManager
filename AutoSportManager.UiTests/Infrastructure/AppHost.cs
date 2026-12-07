using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace AutoSportManager.UiTests.Infrastructure;


public sealed class AppHost : IAsyncDisposable
{
    private static readonly WebAppSettings Settings = TestSettings.WebApp;

    private readonly Process process;
    private readonly string databaseDir;

    public string BaseUrl { get; }

    private AppHost(Process process, string baseUrl, string databaseDir)
    {
        this.process = process;
        this.databaseDir = databaseDir;
        BaseUrl = baseUrl;
    }

    public static async Task<AppHost> StartAsync()
    {
        var baseUrl = $"http://127.0.0.1:{GetFreePort()}";
        var databaseDir = Directory.CreateTempSubdirectory("autosport-uitest-").FullName;

        var startInfo = new ProcessStartInfo("dotnet", Settings.DllPath)
        {
            WorkingDirectory = Settings.FullProjectDir,
            CreateNoWindow = true,
        };
        startInfo.Environment["ASPNETCORE_ENVIRONMENT"] = "Development";
        startInfo.Environment["ASPNETCORE_URLS"] = baseUrl;
        startInfo.Environment["ConnectionStrings__Default"] = $"Data Source={Path.Combine(databaseDir, "autosport.db")}";
        startInfo.Environment["Database__SeedDemoData"] = "true";

        var host = new AppHost(Process.Start(startInfo)!, baseUrl, databaseDir);
        await host.WaitUntilReadyAsync();
        return host;
    }

    private async Task WaitUntilReadyAsync()
    {
        using var http = new HttpClient();
        var deadline = DateTime.UtcNow.AddSeconds(Settings.StartTimeoutSeconds);
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                await http.GetAsync(BaseUrl);
                return;
            }
            catch (HttpRequestException)
            {
                await Task.Delay(200);
            }
        }
        await DisposeAsync();
        throw new TimeoutException("The web app did not start.");
    }

    public async ValueTask DisposeAsync()
    {
        if (!process.HasExited)
        {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync();
        }
        process.Dispose();
        await DeleteDatabaseDirAsync();
    }

    // Windows may keep the DB file locked for a moment after the process has exited, so retry a few times.
    // If it still fails, leave the folder: it is in %TEMP%, and a failed cleanup must not fail the test.
    private async Task DeleteDatabaseDirAsync()
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            try
            {
                Directory.Delete(databaseDir, recursive: true);
                return;
            }
            catch (IOException)
            {
                await Task.Delay(200);
            }
        }
    }

    private static int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}
