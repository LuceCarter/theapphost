using TheAppHost.Data;
using TheAppHost.Worker.Jobs;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using System.ClientModel;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.AddMongoDBClient("apphost-db");
builder.AddRedisClient("cache");

builder.Services.AddDataServices();

builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var endpoint = config["AzureOpenAI:Endpoint"]!;
    var apiKey = config["AzureOpenAI:ApiKey"]!;
    var deployment = config["AzureOpenAI:EmbeddingDeployment"] ?? "text-embedding-3-small";

    return new AzureOpenAIClient(
            new Uri(endpoint),
            new ApiKeyCredential(apiKey))
        .AsEmbeddingGenerator(deployment);
});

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
