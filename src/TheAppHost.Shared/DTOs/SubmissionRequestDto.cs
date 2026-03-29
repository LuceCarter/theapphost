using TheAppHost.Shared.Constants;

namespace TheAppHost.Shared.DTOs;

public class SubmissionRequestDto
{
    public string Title { get; set; } = default!;
    public string Url { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string SubmittedBy { get; set; } = default!;
    public string SubmitterEmail { get; set; } = default!;
    public LinkCategory SuggestedCategory { get; set; }
}
