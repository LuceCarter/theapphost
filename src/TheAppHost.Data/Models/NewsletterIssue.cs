using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TheAppHost.Data.Models;

public class NewsletterIssue
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("issueNumber")]
    public int IssueNumber { get; set; }

    [BsonElement("title")]
    public string Title { get; set; } = default!;

    [BsonElement("intro")]
    public string Intro { get; set; } = default!;

    [BsonElement("links")]
    public List<CuratedLink> Links { get; set; } = [];

    [BsonElement("publishedAt")]
    public DateTime PublishedAt { get; set; }

    [BsonElement("isPublished")]
    public bool IsPublished { get; set; }

    [BsonElement("tags")]
    public List<string> Tags { get; set; } = [];
}
