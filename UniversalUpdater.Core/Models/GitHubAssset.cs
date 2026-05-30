using System.Text.Json.Serialization;

namespace UniversalUpdater.Core.Models;

public class GitHubAsset
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("browser_downlaod_url")]
    public string DownloadUrl { get; set; } = string.Empty;
}