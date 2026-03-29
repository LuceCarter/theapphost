namespace TheAppHost.Shared.Models;

public class NuGetPackage
{
    public string PackageId { get; set; } = default!;
    public string Version { get; set; } = default!;
    public string NuGetUrl { get; set; } = default!;
}
