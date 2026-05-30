using System.Net.Http.Headers;
using System.Text.Json;
using UniversalUpdater.Core.Models;

namespace UniversalUpdater.Core.Services;

public class GitHubService
{
    private readonly HttpClient _client;

    public GitHubService()
    {
        _client = new HttpClient();

        _client.DefaultRequestHeaders.UserAgent.Add(
            new ProductInfoHeaderValue("UniversalUpdater", "1.0"));
    }

    public async Task<GitHubRelease?> GetLatestReleaseAsync(string owner, string repository)
    {
        string url = $"https://api.github.com/repos/{owner}/{repository}/releases/latest";

        var response = await _client.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"GitHub Error: {response.StatusCode}");
            return null;
        }

        string json = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<GitHubRelease>(json);
    }
}