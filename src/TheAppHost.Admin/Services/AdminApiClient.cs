using System.Net.Http.Json;
using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Admin.Services;

public class AdminApiClient(HttpClient http)
{
    // Newsletter
    public Task<List<NewsletterIssueSummaryDto>?> GetIssuesAsync(CancellationToken ct = default)
        => http.GetFromJsonAsync<List<NewsletterIssueSummaryDto>>("/api/newsletter", ct);

    public Task<NewsletterIssue?> GetIssueAsync(int issueNumber, CancellationToken ct = default)
        => http.GetFromJsonAsync<NewsletterIssue>($"/api/newsletter/{issueNumber}", ct);

    public async Task<NewsletterIssue?> CreateIssueAsync(NewsletterIssue issue, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("/api/newsletter", issue, ct);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<NewsletterIssue>(ct)
            : null;
    }

    public Task<HttpResponseMessage> UpdateIssueAsync(string id, NewsletterIssue issue, CancellationToken ct = default)
        => http.PutAsJsonAsync($"/api/newsletter/{id}", issue, ct);

    // Submissions
    public Task<List<CommunitySubmission>?> GetPendingSubmissionsAsync(CancellationToken ct = default)
        => http.GetFromJsonAsync<List<CommunitySubmission>>("/api/submissions/pending", ct);

    public Task<HttpResponseMessage> ApproveSubmissionAsync(string id, CancellationToken ct = default)
        => http.PutAsync($"/api/submissions/{id}/approve", null, ct);

    public Task<HttpResponseMessage> RejectSubmissionAsync(string id, CancellationToken ct = default)
        => http.PutAsync($"/api/submissions/{id}/reject", null, ct);

    // Releases
    public Task<List<AspireReleaseDto>?> GetReleasesAsync(CancellationToken ct = default)
        => http.GetFromJsonAsync<List<AspireReleaseDto>>("/api/releases", ct);
}
