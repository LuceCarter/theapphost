using TheAppHost.Data.Repositories;
using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Api.Services;

public class ReleasesService(IReleasesRepository repo) : IReleasesService
{
    public async Task<List<AspireReleaseDto>> GetAllReleasesAsync(CancellationToken ct = default)
    {
        var releases = await repo.GetAllAsync(ct);

        return releases.Select(r => new AspireReleaseDto
        {
            Id = r.Id,
            Version = r.Version,
            Name = r.Name,
            Body = r.Body,
            HtmlUrl = r.HtmlUrl,
            PublishedAt = r.PublishedAt,
            IsPrerelease = r.IsPrerelease
        }).ToList();
    }

    public Task<AspireRelease?> GetReleaseAsync(string version, CancellationToken ct = default)
        => repo.GetByVersionAsync(version, ct);
}
