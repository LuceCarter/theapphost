using TheAppHost.Shared.Constants;

namespace TheAppHost.Shared.Models;

public class CuratedLink
{
    public string Id { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Url { get; set; } = default!;
    public string Summary { get; set; } = default!;
    public string Author { get; set; } = default!;
    public LinkCategory Category { get; set; }
    public List<string> Tags { get; set; } = [];
    public DateTime SubmittedAt { get; set; }
    public bool IsApproved { get; set; }
    public string? IssueId { get; set; }
}
