using System.Net.Http.Json;
using System.Text.Json.Serialization;
using TheAppHost.Data.Repositories;
using TheAppHost.Shared.Models;

namespace TheAppHost.Worker.Jobs;

public class NuGetPackageSyncJob(
    IServiceScopeFactory scopeFactory,
    IHttpClientFactory httpClientFactory,
    ILogger<NuGetPackageSyncJob> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(6);

    private static readonly string[] TrackedPackages =
    [
        "Aspire.Hosting.AppHost",
        "Aspire.Hosting.MongoDB",
        "Aspire.Hosting.Redis",
        "Aspire.MongoDB.Driver",
        "Aspire.StackExchange.Redis"
    ];

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await SyncPackagesAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error syncing NuGet packages");
            }

            await Task.Delay(Interval, ct);
        }
    }

    private async Task SyncPackagesAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var releasesRepo = scope.ServiceProvider.GetRequiredService<IReleasesRepository>();

        var releases = await releasesRepo.GetAllAsync(ct);
        var client = httpClientFactory.CreateClient("nuget");

        foreach (var release in releases.Where(r => r.Packages.Count == 0))
        {
            var packages = new List<NuGetPackage>();

            foreach (var packageId in TrackedPackages)
            {
                var url = $"https://api.nuget.org/v3-flatcontainer/{packageId.ToLower()}/index.json";

                try
                {
                    var index = await client.GetFromJsonAsync<NuGetIndex>(url, ct);
                    var matchingVersion = index?.Versions
                        .FirstOrDefault(v => v.StartsWith(
                            release.Version.TrimStart('v'),
                            StringComparison.OrdinalIgnoreCase));

                    if (matchingVersion is not null)
                    {
                        packages.Add(new NuGetPackage
                        {
                            PackageId = packageId,
                            Version = matchingVersion,
                            NuGetUrl = $"https://www.nuget.org/packages/{packageId}/{matchingVersion}"
                        });
                    }
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "Could not fetch NuGet data for {Package}", packageId);
                }
            }

            if (packages.Count > 0)
            {
                release.Packages = packages;
                await releasesRepo.UpsertAsync(release, ct);
                logger.LogInformation(
                    "Updated {Count} packages for release {Version}",
                    packages.Count, release.Version);
            }
        }
    }

    private sealed record NuGetIndex(
        [property: JsonPropertyName("versions")] List<string> Versions);
}
