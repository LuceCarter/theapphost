namespace TheAppHost.Shared.DTOs;

public class AspireReleaseDto
{
    public string Id { get; set; } = default!;
    public string Version { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Body { get; set; } = default!;
    public string HtmlUrl { get; set; } = default!;
    public DateTime PublishedAt { get; set; }
    public bool IsPrerelease { get; set; }
}
