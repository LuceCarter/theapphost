using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TheAppHost.Shared.Constants;

namespace TheAppHost.Data.Models;

public class CuratedLink
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("title")]
    public string Title { get; set; } = default!;

    [BsonElement("url")]
    public string Url { get; set; } = default!;

    [BsonElement("summary")]
    public string Summary { get; set; } = default!;

    [BsonElement("author")]
    public string Author { get; set; } = default!;

    [BsonElement("category")]
    public LinkCategory Category { get; set; }

    [BsonElement("tags")]
    public List<string> Tags { get; set; } = [];

    [BsonElement("submittedAt")]
    public DateTime SubmittedAt { get; set; }

    [BsonElement("isApproved")]
    public bool IsApproved { get; set; }

    [BsonElement("issueId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? IssueId { get; set; }

    [BsonElement("embedding")]
    public float[]? Embedding { get; set; }
}
