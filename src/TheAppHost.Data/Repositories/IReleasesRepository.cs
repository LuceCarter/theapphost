using SM = TheAppHost.Shared.Models;

namespace TheAppHost.Data.Repositories;

public interface IReleasesRepository
{
    Task<List<SM.AspireRelease>> GetAllAsync(CancellationToken ct = default);
    Task<SM.AspireRelease?> GetByVersionAsync(string version, CancellationToken ct = default);
    Task UpsertAsync(SM.AspireRelease release, CancellationToken ct = default);
}
