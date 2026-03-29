using TheAppHost.Api.Services;

namespace TheAppHost.Api.Controllers;

public static class ReleasesEndpoints
{
    public static IEndpointRouteBuilder MapReleasesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/releases")
            .WithTags("Releases");

        group.MapGet("/", async (IReleasesService svc, CancellationToken ct) =>
            Results.Ok(await svc.GetAllReleasesAsync(ct)));

        group.MapGet("/{version}", async (
            string version,
            IReleasesService svc,
            CancellationToken ct) =>
        {
            var release = await svc.GetReleaseAsync(version, ct);
            return release is null ? Results.NotFound() : Results.Ok(release);
        });

        return app;
    }
}
