using System.Text.Json.Serialization;

namespace UniversalUpdater.Core.Models;

public class GitHubRelease
{
    [JsonPropertyName("tag_Name")]
    public string TagName { get; set; } = string.Empty;

    [JsonPropertyName("assets")]
    public List<GitHubAsset> Assets { get; set; } = [];
}