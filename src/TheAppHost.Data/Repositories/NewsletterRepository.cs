using MongoDB.Driver;
using TheAppHost.Data.Models;
using SM = TheAppHost.Shared.Models;

namespace TheAppHost.Data.Repositories;

public class NewsletterRepository(DatabaseService db) : INewsletterRepository
{
    public async Task<List<SM.NewsletterIssue>> GetAllPublishedAsync(CancellationToken ct = default)
    {
        var docs = await db.NewsletterIssues
            .Find(x => x.IsPublished)
            .SortByDescending(x => x.IssueNumber)
            .ToListAsync(ct);

        return docs.Select(ToShared).ToList();
    }

    public async Task<SM.NewsletterIssue?> GetByIssueNumberAsync(int issueNumber, CancellationToken ct = default)
    {
        var doc = await db.NewsletterIssues
            .Find(x => x.IssueNumber == issueNumber)
            .FirstOrDefaultAsync(ct);

        return doc is null ? null : ToShared(doc);
    }

    public async Task<SM.NewsletterIssue?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var doc = await db.NewsletterIssues
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(ct);

        return doc is null ? null : ToShared(doc);
    }

    public async Task<SM.NewsletterIssue> CreateAsync(SM.NewsletterIssue issue, CancellationToken ct = default)
    {
        var doc = ToData(issue);
        await db.NewsletterIssues.InsertOneAsync(doc, cancellationToken: ct);
        issue.Id = doc.Id;
        return issue;
    }

    public async Task UpdateAsync(SM.NewsletterIssue issue, CancellationToken ct = default)
    {
        var doc = ToData(issue);
        await db.NewsletterIssues.ReplaceOneAsync(
            x => x.Id == issue.Id, doc, cancellationToken: ct);
    }

    private static SM.NewsletterIssue ToShared(NewsletterIssue doc) => new()
    {
        Id = doc.Id,
        IssueNumber = doc.IssueNumber,
        Title = doc.Title,
        Intro = doc.Intro,
        Links = doc.Links.Select(LinkToShared).ToList(),
        PublishedAt = doc.PublishedAt,
        IsPublished = doc.IsPublished,
        Tags = doc.Tags
    };

    private static SM.CuratedLink LinkToShared(CuratedLink doc) => new()
    {
        Id = doc.Id,
        Title = doc.Title,
        Url = doc.Url,
        Summary = doc.Summary,
        Author = doc.Author,
        Category = doc.Category,
        Tags = doc.Tags,
        SubmittedAt = doc.SubmittedAt,
        IsApproved = doc.IsApproved,
        IssueId = doc.IssueId
    };

    private static NewsletterIssue ToData(SM.NewsletterIssue model) => new()
    {
        Id = model.Id,
        IssueNumber = model.IssueNumber,
        Title = model.Title,
        Intro = model.Intro,
        Links = model.Links.Select(LinkToData).ToList(),
        PublishedAt = model.PublishedAt,
        IsPublished = model.IsPublished,
        Tags = model.Tags
    };

    private static CuratedLink LinkToData(SM.CuratedLink model) => new()
    {
        Id = model.Id,
        Title = model.Title,
        Url = model.Url,
        Summary = model.Summary,
        Author = model.Author,
        Category = model.Category,
        Tags = model.Tags,
        SubmittedAt = model.SubmittedAt,
        IsApproved = model.IsApproved,
        IssueId = model.IssueId
    };
}
