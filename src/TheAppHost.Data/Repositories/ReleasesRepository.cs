using MongoDB.Driver;
using TheAppHost.Data.Models;
using SM = TheAppHost.Shared.Models;

namespace TheAppHost.Data.Repositories;

public class ReleasesRepository(DatabaseService db) : IReleasesRepository
{
    public async Task<List<SM.AspireRelease>> GetAllAsync(CancellationToken ct = default)
    {
        var docs = await db.Releases
            .Find(_ => true)
            .SortByDescending(x => x.PublishedAt)
            .ToListAsync(ct);

        return docs.Select(ToShared).ToList();
    }

    public async Task<SM.AspireRelease?> GetByVersionAsync(string version, CancellationToken ct = default)
    {
        var doc = await db.Releases
            .Find(x => x.Version == version)
            .FirstOrDefaultAsync(ct);

        return doc is null ? null : ToShared(doc);
    }

    public async Task UpsertAsync(SM.AspireRelease release, CancellationToken ct = default)
{
    // Check if a document already exists for this version
    var existing = await db.Releases
        .Find(x => x.Version == release.Version)
        .FirstOrDefaultAsync(ct);

    var doc = ToData(release);

    if (existing is not null)
    {
        // Preserve the existing _id — MongoDB won't allow changing it
        doc.Id = existing.Id;
    }
    else if (string.IsNullOrEmpty(doc.Id))
    {
        // New document — generate a fresh ObjectId
        doc.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
    }

    await db.Releases.ReplaceOneAsync(
        x => x.Version == release.Version,
        doc,
        new ReplaceOptions { IsUpsert = true },
        ct);
}


    private static SM.AspireRelease ToShared(AspireRelease doc) => new()
    {
        Id = doc.Id,
        Version = doc.Version,
        Name = doc.Name,
        Body = doc.Body,
        HtmlUrl = doc.HtmlUrl,
        PublishedAt = doc.PublishedAt,
        IsPrerelease = doc.IsPrerelease,
        Packages = doc.Packages.Select(p => new SM.NuGetPackage
        {
            PackageId = p.PackageId,
            Version = p.Version,
            NuGetUrl = p.NuGetUrl
        }).ToList()
    };

    private static AspireRelease ToData(SM.AspireRelease model) => new()
    {
        Id = model.Id,
        Version = model.Version,
        Name = model.Name,
        Body = model.Body,
        HtmlUrl = model.HtmlUrl,
        PublishedAt = model.PublishedAt,
        IsPrerelease = model.IsPrerelease,
        Packages = model.Packages.Select(p => new NuGetPackage
        {
            PackageId = p.PackageId,
            Version = p.Version,
            NuGetUrl = p.NuGetUrl
        }).ToList()
    };
}
