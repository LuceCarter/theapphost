using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Api.Services;

public interface IReleasesService
{
    Task<List<AspireReleaseDto>> GetAllReleasesAsync(CancellationToken ct = default);
    Task<AspireRelease?> GetReleaseAsync(string version, CancellationToken ct = default);
}
