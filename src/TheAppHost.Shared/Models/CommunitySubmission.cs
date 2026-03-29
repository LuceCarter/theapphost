using TheAppHost.Shared.Constants;

namespace TheAppHost.Shared.Models;

public class CommunitySubmission
{
    public string Id { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Url { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string SubmittedBy { get; set; } = default!;
    public string SubmitterEmail { get; set; } = default!;
    public LinkCategory SuggestedCategory { get; set; }
    public DateTime SubmittedAt { get; set; }
    public SubmissionStatus Status { get; set; }
}
