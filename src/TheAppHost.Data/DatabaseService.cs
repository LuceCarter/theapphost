using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using TheAppHost.Data.Models;

namespace TheAppHost.Data;

public class DatabaseService
{
    private readonly IMongoDatabase _db;

    public DatabaseService(IMongoClient client, IConfiguration config)
    {
        var dbName = config["MongoDB:DatabaseName"] ?? "apphost-db";
    _db = client.GetDatabase(dbName);
    }

    public IMongoCollection<NewsletterIssue> NewsletterIssues =>
        _db.GetCollection<NewsletterIssue>("newsletter_issues");

    public IMongoCollection<CuratedLink> CuratedLinks =>
        _db.GetCollection<CuratedLink>("curated_links");

    public IMongoCollection<AspireRelease> Releases =>
        _db.GetCollection<AspireRelease>("releases");

    public IMongoCollection<CommunitySubmission> Submissions =>
        _db.GetCollection<CommunitySubmission>("submissions");
}
