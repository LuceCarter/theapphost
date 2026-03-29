using TheAppHost.Shared.Constants;
using TheAppHost.Shared.DTOs;
using TheAppHost.Shared.Models;

namespace TheAppHost.Api.Services;

public interface ISubmissionsService
{
    Task<CommunitySubmission> SubmitAsync(SubmissionRequestDto request, CancellationToken ct = default);
    Task<List<CommunitySubmission>> GetPendingAsync(CancellationToken ct = default);
    Task ApproveAsync(string id, CancellationToken ct = default);
    Task RejectAsync(string id, CancellationToken ct = default);
}
