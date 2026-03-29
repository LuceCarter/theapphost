namespace TheAppHost.Shared.DTOs;

public class NewsletterIssueSummaryDto
{
    public string Id { get; set; } = default!;
    public int IssueNumber { get; set; }
    public string Title { get; set; } = default!;
    public string Intro { get; set; } = default!;
    public DateTime PublishedAt { get; set; }
    public int LinkCount { get; set; }
    public List<string> Tags { get; set; } = [];
}
