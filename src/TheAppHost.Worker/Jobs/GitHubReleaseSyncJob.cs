using System.Net.Http.Json;
using System.Text.Json.Serialization;
using StackExchange.Redis;
using TheAppHost.Data.Repositories;
using TheAppHost.Shared.Models;

namespace TheAppHost.Worker.Jobs;

public class GitHubReleaseSyncJob(
    IServiceScopeFactory scopeFactory,
    IConnectionMultiplexer redis,
    IHttpClientFactory httpClientFactory,
    ILogger<GitHubReleaseSyncJob> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);
    private const string CacheKey = "github:aspire:releases";
    private const string GitHubApiUrl =
        "https://api.github.com/repos/dotnet/aspire/releases?per_page=20";

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await SyncReleasesAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error syncing GitHub releases");
            }

            await Task.Delay(Interval, ct);
        }
    }

    private async Task SyncReleasesAsync(CancellationToken ct)
    {
        var cache = redis.GetDatabase();
        var cached = await cache.StringGetAsync(CacheKey);

        List<GitHubRelease>? releases;

        if (cached.HasValue)
        {
            releases = System.Text.Json.JsonSerializer
                .Deserialize<List<GitHubRelease>>((string)cached!);
        }
        else
        {
            var client = httpClientFactory.CreateClient("github");
            releases = await client.GetFromJsonAsync<List<GitHubRelease>>(GitHubApiUrl, ct);

            if (releases is not null)
            {
                await cache.StringSetAsync(
                    CacheKey,
                    System.Text.Json.JsonSerializer.Serialize(releases),
                    TimeSpan.FromHours(1));
            }
        }

        if (releases is null) return;

        logger.LogInformation("Syncing {Count} releases from GitHub", releases.Count);

        using var scope = scopeFactory.CreateScope();
        var releasesRepo = scope.ServiceProvider.GetRequiredService<IReleasesRepository>();

        foreach (var release in releases)
        {
            var model = new AspireRelease
            {
                Version = release.TagName,
                Name = release.Name,
                Body = release.Body ?? string.Empty,
                HtmlUrl = release.HtmlUrl,
                PublishedAt = release.PublishedAt,
                IsPrerelease = release.Prerelease
            };

            await releasesRepo.UpsertAsync(model, ct);
        }
    }

    private sealed record GitHubRelease(
        [property: JsonPropertyName("tag_name")] string TagName,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("body")] string? Body,
        [property: JsonPropertyName("html_url")] string HtmlUrl,
        [property: JsonPropertyName("published_at")] DateTime PublishedAt,
        [property: JsonPropertyName("prerelease")] bool Prerelease);
}
