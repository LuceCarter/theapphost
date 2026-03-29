using MongoDB.Driver;
using TheAppHost.Data.Models;
using TheAppHost.Shared.Constants;
using SM = TheAppHost.Shared.Models;

namespace TheAppHost.Data.Repositories;

public class SubmissionsRepository(DatabaseService db) : ISubmissionsRepository
{
    public async Task<List<SM.CommunitySubmission>> GetPendingAsync(CancellationToken ct = default)
    {
        var docs = await db.Submissions
            .Find(x => x.Status == SubmissionStatus.Pending)
            .SortByDescending(x => x.SubmittedAt)
            .ToListAsync(ct);

        return docs.Select(ToShared).ToList();
    }

    public async Task<SM.CommunitySubmission> CreateAsync(SM.CommunitySubmission submission, CancellationToken ct = default)
    {
        var doc = ToData(submission);
        await db.Submissions.InsertOneAsync(doc, cancellationToken: ct);
        submission.Id = doc.Id;
        return submission;
    }

    public async Task UpdateStatusAsync(string id, SubmissionStatus status, CancellationToken ct = default)
    {
        await db.Submissions.UpdateOneAsync(
            x => x.Id == id,
            Builders<CommunitySubmission>.Update.Set(x => x.Status, status),
            cancellationToken: ct);
    }

    private static SM.CommunitySubmission ToShared(CommunitySubmission doc) => new()
    {
        Id = doc.Id,
        Title = doc.Title,
        Url = doc.Url,
        Description = doc.Description,
        SubmittedBy = doc.SubmittedBy,
        SubmitterEmail = doc.SubmitterEmail,
        SuggestedCategory = doc.SuggestedCategory,
        SubmittedAt = doc.SubmittedAt,
        Status = doc.Status
    };

    private static CommunitySubmission ToData(SM.CommunitySubmission model) => new()
    {
        Id = model.Id,
        Title = model.Title,
        Url = model.Url,
        Description = model.Description,
        SubmittedBy = model.SubmittedBy,
        SubmitterEmail = model.SubmitterEmail,
        SuggestedCategory = model.SuggestedCategory,
        SubmittedAt = model.SubmittedAt,
        Status = model.Status
    };
}
