using Microsoft.Extensions.DependencyInjection;
using TheAppHost.Data.Repositories;

namespace TheAppHost.Data;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataServices(this IServiceCollection services)
    {
        services.AddSingleton<DatabaseService>();
        services.AddScoped<INewsletterRepository, NewsletterRepository>();
        services.AddScoped<IReleasesRepository, ReleasesRepository>();
        services.AddScoped<ISubmissionsRepository, SubmissionsRepository>();

        return services;
    }
}
