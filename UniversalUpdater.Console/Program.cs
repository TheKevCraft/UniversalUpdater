
using System.Text.Json;
using UniversalUpdater.Core;
using UniversalUpdater.Core.Models;

if (!File.Exists("updater.json"))
{
    Console.WriteLine("updater.json not found.");
    return;
}

var config = JsonSerializer.Deserialize<UpdaterConfig>(await File.ReadAllTextAsync("updater.json"));

if (config == null)
{
    Console.WriteLine("Config inkorrekt.");
    return;
}

var updater = new Updater();

bool updateAvailable = await updater.IsUpdateAvailable(config);

if (updateAvailable)
{
    Console.WriteLine("Update available!.");
}
else
{
    Console.WriteLine("No Update available.");
}
