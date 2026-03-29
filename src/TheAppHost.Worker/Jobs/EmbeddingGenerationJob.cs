using Microsoft.Extensions.AI;
using MongoDB.Driver;
using TheAppHost.Data;

namespace TheAppHost.Worker.Jobs;

public class EmbeddingGenerationJob(IServiceScopeFactory scopeFactory,
    IEmbeddingGenerator<string, Embedding<float>>? embeddingGenerator,
    ILogger<EmbeddingGenerationJob> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        if (embeddingGenerator is null)
        {
            logger.LogWarning("Embedding generator not configured — job disabled");
            return;
        }
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingEmbeddingsAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Error generating embeddings");
            }

            await Task.Delay(Interval, ct);
        }
    }

    private async Task ProcessPendingEmbeddingsAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseService>();

        var pending = await db.CuratedLinks
            .Find(x => x.Embedding == null && x.IsApproved)
            .ToListAsync(ct);

        if (pending.Count == 0) return;

        logger.LogInformation("Generating embeddings for {Count} links", pending.Count);

        foreach (var doc in pending)
        {
            var input = $"{doc.Title}. {doc.Summary}. {string.Join(" ", doc.Tags)}";

            var result = await embeddingGenerator
                .GenerateEmbeddingVectorAsync(input, cancellationToken: ct);

            await db.CuratedLinks.UpdateOneAsync(
                x => x.Id == doc.Id,
                Builders<TheAppHost.Data.Models.CuratedLink>.Update
                    .Set(x => x.Embedding, result.ToArray()),
                cancellationToken: ct);

            logger.LogDebug("Generated embedding for link {Id}: {Title}", doc.Id, doc.Title);
        }

        logger.LogInformation("Embedding generation complete for {Count} links", pending.Count);
    }
}
