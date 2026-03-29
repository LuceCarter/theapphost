namespace TheAppHost.Api.Controllers;

public static class SearchEndpoints
{
    public static IEndpointRouteBuilder MapSearchEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/search")
            .WithTags("Search");

        group.MapGet("/", (string q) =>
            Results.Ok(new { query = q, results = Array.Empty<object>() }));

        return app;
    }
}
