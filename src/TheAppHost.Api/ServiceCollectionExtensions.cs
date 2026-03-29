using TheAppHost.Api.Services;

namespace TheAppHost.Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddScoped<INewsletterService, NewsletterService>();
        services.AddScoped<IReleasesService, ReleasesService>();
        services.AddScoped<ISubmissionsService, SubmissionsService>();

        return services;
    }
}
