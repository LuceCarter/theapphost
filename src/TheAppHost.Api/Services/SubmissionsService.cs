using TheAppHost.Data.Repositories;
using TheAppHost.Shared.Constants;
using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Api.Services;

public class SubmissionsService(ISubmissionsRepository repo) : ISubmissionsService
{
    public Task<CommunitySubmission> SubmitAsync(SubmissionRequestDto request, CancellationToken ct = default)
    {
        var submission = new CommunitySubmission
        {
            Title = request.Title,
            Url = request.Url,
            Description = request.Description,
            SubmittedBy = request.SubmittedBy,
            SubmitterEmail = request.SubmitterEmail,
            SuggestedCategory = request.SuggestedCategory,
            SubmittedAt = DateTime.UtcNow,
            Status = SubmissionStatus.Pending
        };

        return repo.CreateAsync(submission, ct);
    }

    public Task<List<CommunitySubmission>> GetPendingAsync(CancellationToken ct = default)
        => repo.GetPendingAsync(ct);

    public Task ApproveAsync(string id, CancellationToken ct = default)
        => repo.UpdateStatusAsync(id, SubmissionStatus.Approved, ct);

    public Task RejectAsync(string id, CancellationToken ct = default)
        => repo.UpdateStatusAsync(id, SubmissionStatus.Rejected, ct);
}
