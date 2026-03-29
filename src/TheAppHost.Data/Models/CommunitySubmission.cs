using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TheAppHost.Shared.Constants;

namespace TheAppHost.Data.Models;

public class CommunitySubmission
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("title")]
    public string Title { get; set; } = default!;

    [BsonElement("url")]
    public string Url { get; set; } = default!;

    [BsonElement("description")]
    public string Description { get; set; } = default!;

    [BsonElement("submittedBy")]
    public string SubmittedBy { get; set; } = default!;

    [BsonElement("submitterEmail")]
    public string SubmitterEmail { get; set; } = default!;

    [BsonElement("suggestedCategory")]
    public LinkCategory SuggestedCategory { get; set; }

    [BsonElement("submittedAt")]
    public DateTime SubmittedAt { get; set; }

    [BsonElement("status")]
    public SubmissionStatus Status { get; set; }
}
