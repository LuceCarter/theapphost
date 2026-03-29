using TheAppHost.Api.Services;
using TheAppHost.Shared.DTOs;

namespace TheAppHost.Api.Controllers;

public static class SubmissionsEndpoints
{
    public static IEndpointRouteBuilder MapSubmissionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/submissions")
            .WithTags("Submissions");

        group.MapPost("/", async (
            SubmissionRequestDto request,
            ISubmissionsService svc,
            CancellationToken ct) =>
        {
            var submission = await svc.SubmitAsync(request, ct);
            return Results.Created($"/api/submissions/{submission.Id}", submission);
        });

        group.MapGet("/pending", async (ISubmissionsService svc, CancellationToken ct) =>
            Results.Ok(await svc.GetPendingAsync(ct)));

        group.MapPut("/{id}/approve", async (
            string id,
            ISubmissionsService svc,
            CancellationToken ct) =>
        {
            await svc.ApproveAsync(id, ct);
            return Results.NoContent();
        });

        group.MapPut("/{id}/reject", async (
            string id,
            ISubmissionsService svc,
            CancellationToken ct) =>
        {
            await svc.RejectAsync(id, ct);
            return Results.NoContent();
        });

        return app;
    }
}
