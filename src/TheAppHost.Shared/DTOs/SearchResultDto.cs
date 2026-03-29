using TheAppHost.Shared.Constants;

namespace TheAppHost.Shared.DTOs;

public class SearchResultDto
{
    public string Id { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Url { get; set; } = default!;
    public string Summary { get; set; } = default!;
    public LinkCategory Category { get; set; }
    public double Score { get; set; }
}
