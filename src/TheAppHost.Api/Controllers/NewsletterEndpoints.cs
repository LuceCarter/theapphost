using TheAppHost.Api.Services;
using TheAppHost.Shared.Models;

namespace TheAppHost.Api.Controllers;

public static class NewsletterEndpoints
{
    public static IEndpointRouteBuilder MapNewsletterEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/newsletter")
            .WithTags("Newsletter");

        group.MapGet("/", async (INewsletterService svc, CancellationToken ct) =>
            Results.Ok(await svc.GetAllIssuesAsync(ct)));

        group.MapGet("/{issueNumber:int}", async (
            int issueNumber,
            INewsletterService svc,
            CancellationToken ct) =>
        {
            var issue = await svc.GetIssueAsync(issueNumber, ct);
            return issue is null ? Results.NotFound() : Results.Ok(issue);
        });

        group.MapPost("/", async (
            NewsletterIssue issue,
            INewsletterService svc,
            CancellationToken ct) =>
        {
            var created = await svc.CreateIssueAsync(issue, ct);
            return Results.Created($"/api/newsletter/{created.IssueNumber}", created);
        });

        group.MapPut("/{id}", async (
            string id,
            NewsletterIssue issue,
            INewsletterService svc,
            CancellationToken ct) =>
        {
            issue.Id = id;
            await svc.UpdateIssueAsync(issue, ct);
            return Results.NoContent();
        });

        return app;
    }
}
