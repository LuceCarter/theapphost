using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Api.Services;

public interface INewsletterService
{
    Task<List<NewsletterIssueSummaryDto>> GetAllIssuesAsync(CancellationToken ct = default);
    Task<NewsletterIssue?> GetIssueAsync(int issueNumber, CancellationToken ct = default);
    Task<NewsletterIssue> CreateIssueAsync(NewsletterIssue issue, CancellationToken ct = default);
    Task UpdateIssueAsync(NewsletterIssue issue, CancellationToken ct = default);
}
