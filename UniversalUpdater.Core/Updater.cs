using UniversalUpdater.Core.Models;
using UniversalUpdater.Core.Services;

namespace UniversalUpdater.Core;

public class Updater
{
    private readonly GitHubService _gitHubService;
    private readonly UpdateService _updateService;

    public Updater()
    {
        _gitHubService = new GitHubService();
        _updateService = new UpdateService();
    }

    /*public async Task CheckAsync(UpdaterConfig config)
    {
        Console.WriteLine($"Check {config.Repository}...");

        var release = await _gitHubService.GetLatestReleaseAsync(config.Owner, config.Repository);

        if (release == null)
        {
            Console.WriteLine("No Release found.");
            return;
        }

        Version latest = new(release.TagName.TrimStart('v'));

        if (latest <= current)
        {
            Console.WriteLine("No Update available.");
            return;
        }

        Console.WriteLine($"Update available: {latest}");
    }*/

    public async Task<bool> IsUpdateAvailable(UpdaterConfig config)
    {
        var release = await _gitHubService.GetLatestReleaseAsync(config.Owner, config.Repository);

        if (release == null)
            return false;

        var localVersion = GetLocalVersion();

        if (!Version.TryParse(release.TagName.TrimStart('v'), out var remoteVersion))
            return false;

        return remoteVersion > localVersion;
    }

    public async Task<string?> DownloadLatestReleaseAsync(UpdaterConfig config)
    {
        var release = await _gitHubService.GetLatestReleaseAsync(config.Owner, config.Repository);

        if (release == null)
            return null;

        // 1. Zip Asset finden
        var asset = release.Assets
            .FirstOrDefault(a => 
                a.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));

        if (asset == null)
        {
            Console.WriteLine("No ZIP-Asset in Release found.");
            return null;
        }

        // 2. Zielpfad im Temp-Ordner
        string tempFile = Path.Combine(Path.GetTempPath(), asset.Name);

        // 3. Download
        using var client = new HttpClient();

        Console.WriteLine($"Download Update: {asset.Name}");

        using var response = await client.GetAsync(asset.DownloadUrl);

        response.EnsureSuccessStatusCode();

        await using var fs = new FileStream(tempFile, FileMode.Create);

        await response.Content.CopyToAsync(fs);

        Console.WriteLine($"Download finished: {tempFile}");

        return tempFile;
    }

    public static Version GetLocalVersion()
    {
        return new Version(
            System.Reflection.Assembly
                .GetExecutingAssembly()
                .GetName()
                .Version?
                .ToString(3) ?? "0.0.0");
    }
}