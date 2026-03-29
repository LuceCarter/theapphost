var builder = DistributedApplication.CreateBuilder(args);

// MongoDB Atlas Local container (via LuceCarter/aspire fork - PR #2)
// Provides a full Atlas-compatible local instance, including Vector Search.
// Switch to the official Aspire.Hosting.MongoDB package once the PR merges.
var mongo = builder.AddMongoDB("mongodb")
.WithMongoExpress()
.WithDataVolume()
    .AddDatabase("apphost-db");

// Redis for caching GitHub Releases API and NuGet API responses
var redis = builder.AddRedis("cache");

// Background worker: embedding generation, GitHub/NuGet sync
// Talks directly to MongoDB — no HTTP hop needed
var worker = builder.AddProject<Projects.TheAppHost_Worker>("worker")
    .WithReference(mongo)
    .WithReference(redis)
    .WaitFor(mongo);

// Minimal API: all business logic and data access
var api = builder.AddProject<Projects.TheAppHost_Api>("api")
    .WithReference(mongo)
    .WithReference(redis)
    .WaitFor(mongo);

// Public-facing Blazor SSR website
// Only talks to the API — never directly to MongoDB
builder.AddProject<Projects.TheAppHost_Web>("web")
    .WithReference(api)
    .WaitFor(api);

// Internal admin Blazor app for newsletter curation
// Also talks only to the API, deployed and secured separately
builder.AddProject<Projects.TheAppHost_Admin>("admin")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
