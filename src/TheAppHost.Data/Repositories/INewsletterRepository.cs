using SM = TheAppHost.Shared.Models;

namespace TheAppHost.Data.Repositories;

public interface INewsletterRepository
{
    Task<List<SM.NewsletterIssue>> GetAllPublishedAsync(CancellationToken ct = default);
    Task<SM.NewsletterIssue?> GetByIssueNumberAsync(int issueNumber, CancellationToken ct = default);
    Task<SM.NewsletterIssue?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<SM.NewsletterIssue> CreateAsync(SM.NewsletterIssue issue, CancellationToken ct = default);
    Task UpdateAsync(SM.NewsletterIssue issue, CancellationToken ct = default);
}
