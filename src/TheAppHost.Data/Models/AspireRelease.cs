using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TheAppHost.Data.Models;

public class AspireRelease
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("version")]
    public string Version { get; set; } = default!;

    [BsonElement("name")]
    public string Name { get; set; } = default!;

    [BsonElement("body")]
    public string Body { get; set; } = default!;

    [BsonElement("htmlUrl")]
    public string HtmlUrl { get; set; } = default!;

    [BsonElement("publishedAt")]
    public DateTime PublishedAt { get; set; }

    [BsonElement("isPrerelease")]
    public bool IsPrerelease { get; set; }

    [BsonElement("packages")]
    public List<NuGetPackage> Packages { get; set; } = [];
}
