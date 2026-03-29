namespace TheAppHost.Shared.Models;

public class AspireRelease
{
    public string Id { get; set; } = default!;
    public string Version { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Body { get; set; } = default!;
    public string HtmlUrl { get; set; } = default!;
    public DateTime PublishedAt { get; set; }
    public bool IsPrerelease { get; set; }
    public List<NuGetPackage> Packages { get; set; } = [];
}
