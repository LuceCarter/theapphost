namespace TheAppHost.Shared.Models;

public class NewsletterIssue
{
    public string Id { get; set; } = default!;
    public int IssueNumber { get; set; }
    public string Title { get; set; } = default!;
    public string Intro { get; set; } = default!;
    public List<CuratedLink> Links { get; set; } = [];
    public DateTime PublishedAt { get; set; }
    public bool IsPublished { get; set; }
    public List<string> Tags { get; set; } = [];
}
