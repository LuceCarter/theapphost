using TheAppHost.Data.Repositories;
using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Api.Services;

public class NewsletterService(INewsletterRepository repo) : INewsletterService
{
    public async Task<List<NewsletterIssueSummaryDto>> GetAllIssuesAsync(CancellationToken ct = default)
    {
        var issues = await repo.GetAllPublishedAsync(ct);

        return issues.Select(i => new NewsletterIssueSummaryDto
        {
            Id = i.Id,
            IssueNumber = i.IssueNumber,
            Title = i.Title,
            Intro = i.Intro,
            PublishedAt = i.PublishedAt,
            LinkCount = i.Links.Count,
            Tags = i.Tags
        }).ToList();
    }

    public Task<NewsletterIssue?> GetIssueAsync(int issueNumber, CancellationToken ct = default)
        => repo.GetByIssueNumberAsync(issueNumber, ct);

    public Task<NewsletterIssue> CreateIssueAsync(NewsletterIssue issue, CancellationToken ct = default)
    {
        issue.PublishedAt = DateTime.UtcNow;
        return repo.CreateAsync(issue, ct);
    }

    public Task UpdateIssueAsync(NewsletterIssue issue, CancellationToken ct = default)
        => repo.UpdateAsync(issue, ct);
}
