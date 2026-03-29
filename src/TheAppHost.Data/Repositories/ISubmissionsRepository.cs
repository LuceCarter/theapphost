using TheAppHost.Shared.Constants;
using SM = TheAppHost.Shared.Models;

namespace TheAppHost.Data.Repositories;

public interface ISubmissionsRepository
{
    Task<List<SM.CommunitySubmission>> GetPendingAsync(CancellationToken ct = default);
    Task<SM.CommunitySubmission> CreateAsync(SM.CommunitySubmission submission, CancellationToken ct = default);
    Task UpdateStatusAsync(string id, SubmissionStatus status, CancellationToken ct = default);
}
