using TheAppHost.Data;
using TheAppHost.Worker.Jobs;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using System.ClientModel;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddMongoDBClient("mongodb");
builder.AddRedisClient("cache");

builder.Services.AddDataServices();

var endpoint = builder.Configuration["AzureOpenAI:Endpoint"];
var apiKey = builder.Configuration["AzureOpenAI:ApiKey"];
var deployment = builder.Configuration["AzureOpenAI:EmbeddingDeployment"]
    ?? "text-embedding-3-small";

if (!string.IsNullOrEmpty(endpoint) && !string.IsNullOrEmpty(apiKey))
{
    builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
        new AzureOpenAIClient(
                new Uri(endpoint),
                new ApiKeyCredential(apiKey))
            .AsEmbeddingGenerator(deployment));
}
else
{
    // Log a warning but don't crash — embedding generation will be skipped
    builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(
        sp =>
        {
            sp.GetRequiredService<ILogger<Program>>()
              .LogWarning("Azure OpenAI not configured — embedding generation disabled");
            return null!;
        });
}

builder.Services.AddHttpClient("github", client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("TheAppHost/1.0");
});

builder.Services.AddHttpClient("nuget", client =>
{
    client.DefaultRequestHeaders.UserAgent.ParseAdd("TheAppHost/1.0");
});

builder.Services.AddHostedService<EmbeddingGenerationJob>();
builder.Services.AddHostedService<GitHubReleaseSyncJob>();
builder.Services.AddHostedService<NuGetPackageSyncJob>();

var host = builder.Build();
host.Run();
