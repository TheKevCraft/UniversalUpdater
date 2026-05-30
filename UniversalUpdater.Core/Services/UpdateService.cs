using System.Diagnostics;
using System.IO.Compression;
using UniversalUpdater.Core.Models;

namespace UniversalUpdater.Core.Services;

public class UpdateService
{
    public async Task InstallLatestResleaeAsync(string zipFile, string applicationDirectory, UpdaterConfig config)
    {
        if (!File.Exists(zipFile))
            throw new FileNotFoundException(zipFile);

        Console.WriteLine("Install Update...");

        StopApplication(config.Executable);

        CreateBackup(applicationDirectory);

        string extractDirectory = Path.Combine(Path.GetTempPath(), $"UniversalerUpdater_{Guid.NewGuid():N}");

        ZipFile.ExtractToDirectory(zipFile, extractDirectory);

        CopyFiles(extractDirectory, applicationDirectory);

        Directory.Delete(extractDirectory, true);

        try
        {
            File.Delete(zipFile);
        }
        catch
        {
            // Ignore
        }

        StartApplication(applicationDirectory, config.Executable);

        Console.WriteLine("Update complete.");

        await Task.CompletedTask;
    }

    private void StopApplication(string executable)
    {
        string processName = Path.GetFileNameWithoutExtension(executable);

        var processes = Process.GetProcessesByName(processName);

        foreach (var process in processes)
        {
            try
            {
                Console.WriteLine($"Beende {process.ProcessName}");

                process.Kill(true);
                process.WaitForExit();
            }
            catch
            {
                // Ignore
            }
        }
    }

    private void StartApplication(string applicationDirectory, string executable)
    {
        string exePath = Path.Combine(applicationDirectory, executable);

        if (!File.Exists(exePath))
        {
            Console.WriteLine($"Datei not found: {exePath}");
            return;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = exePath,
            WorkingDirectory = applicationDirectory,
            UseShellExecute = true
        });
    }

    private void CreateBackup(string sourceDirectory)
    {
        string backupDirectory = Path.Combine(sourceDirectory, "backups", DateTime.Now.ToString("yyyyMMdd_HHmmss"));

        Directory.CreateDirectory(backupDirectory);

        CopyFiles(sourceDirectory, backupDirectory, excludeBackups: true);

        Console.WriteLine($"Backup created: {backupDirectory}");
    }

    private void CopyFiles(string sourceDirectory, string targetDirectory, bool excludeBackups = false)
    {
        foreach (var directory in Directory.GetDirectories(sourceDirectory, "*", SearchOption.AllDirectories))
        {
            if (excludeBackups && directory.Contains($"{Path.DirectorySeparatorChar}backups"))
                continue;

            string relative = Path.GetRelativePath(sourceDirectory, directory);

            Directory.CreateDirectory(Path.Combine(targetDirectory, directory));
        }

        foreach (var file in Directory.GetFiles(sourceDirectory, "*", SearchOption.AllDirectories))
        {
            if (excludeBackups && file.Contains($"{Path.DirectorySeparatorChar}backups"))
                continue;

            string relative = Path.GetRelativePath(sourceDirectory, file);

            string destination = Path.Combine(targetDirectory, relative);

            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);

            File.Copy(file, destination, true);
        }
    }
}