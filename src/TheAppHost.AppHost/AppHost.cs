var builder = DistributedApplication.CreateBuilder(args);

// MongoDB Atlas Local container (via LuceCarter/aspire fork - PR #2)
// Provides a full Atlas-compatible local instance, including Vector Search.
// Switch to the official Aspire.Hosting.MongoDB package once the PR merges.
// Use Atlas connection string in production, local container in development
IResourceBuilder<IResourceWithConnectionString> mongodb;

if (builder.ExecutionContext.IsRunMode)
{
    // Local dev — use container
    mongodb = builder.AddMongoDB("mongodb")
        .WithDataVolume()
        .AddDatabase("apphost-db");
}
else
{
    // Production — use Atlas connection string from environment
    mongodb = builder.AddConnectionString("mongodb");
}

// Redis for caching GitHub Releases API and NuGet API responses
var redis = builder.AddRedis("cache");

// Background worker: embedding generation, GitHub/NuGet sync
// Talks directly to MongoDB — no HTTP hop needed
builder.AddProject<Projects.TheAppHost_Worker>("worker")
    .WithReference(mongodb)
    .WithReference(redis)
    .WaitFor(mongodb);

// Minimal API: all business logic and data access
var api = builder.AddProject<Projects.TheAppHost_Api>("api")
    .WithReference(mongodb)
    .WithReference(redis)
    .WaitFor(mongodb);

// Public-facing Blazor SSR website
// Only talks to the API — never directly to MongoDB
builder.AddProject<Projects.TheAppHost_Web>("web")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

// Internal admin Blazor app for newsletter curation
// Also talks only to the API, deployed and secured separately
builder.AddProject<Projects.TheAppHost_Admin>("admin")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();
builder.Build().Run();
