using Temporvane.Data;
using Temporvane.Repositories;
using Temporvane.Services;

namespace Temporvane.Configuration.Service;

public static class ServiceCollectionExtension
{
    public static IServiceCollection BuilderService(this IServiceCollection services)
    {
        services.AddControllersWithViews();
        services.AddSingleton<DatabaseInitializer>();
        services.AddScoped<CountdownRepository>();
        services.AddScoped<CountdownService>();
        
        
        return services;
    }
}