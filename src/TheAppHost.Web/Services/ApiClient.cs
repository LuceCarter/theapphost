using System.Net.Http.Json;
using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Web.Services;

public class ApiClient(HttpClient http)
{
    // Newsletter
    public Task<List<NewsletterIssueSummaryDto>?> GetNewsletterIssuesAsync(CancellationToken ct = default)
        => http.GetFromJsonAsync<List<NewsletterIssueSummaryDto>>("/api/newsletter", ct);

    public Task<NewsletterIssue?> GetNewsletterIssueAsync(int issueNumber, CancellationToken ct = default)
        => http.GetFromJsonAsync<NewsletterIssue>($"/api/newsletter/{issueNumber}", ct);

    // Releases
    public Task<List<AspireReleaseDto>?> GetReleasesAsync(CancellationToken ct = default)
        => http.GetFromJsonAsync<List<AspireReleaseDto>>("/api/releases", ct);

    public Task<AspireRelease?> GetReleaseAsync(string version, CancellationToken ct = default)
        => http.GetFromJsonAsync<AspireRelease>($"/api/releases/{version}", ct);

    // Search
    public Task<List<SearchResultDto>?> SearchAsync(string query, CancellationToken ct = default)
        => http.GetFromJsonAsync<List<SearchResultDto>>($"/api/search?q={Uri.EscapeDataString(query)}", ct);

    // Submit
    public Task<HttpResponseMessage> SubmitLinkAsync(SubmissionRequestDto request, CancellationToken ct = default)
        => http.PostAsJsonAsync("/api/submissions", request, ct);
}
