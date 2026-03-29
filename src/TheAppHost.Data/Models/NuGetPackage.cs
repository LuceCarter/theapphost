using MongoDB.Bson.Serialization.Attributes;

namespace TheAppHost.Data.Models;

public class NuGetPackage
{
    [BsonElement("packageId")]
    public string PackageId { get; set; } = default!;

    [BsonElement("version")]
    public string Version { get; set; } = default!;

    [BsonElement("nugetUrl")]
    public string NuGetUrl { get; set; } = default!;
}
