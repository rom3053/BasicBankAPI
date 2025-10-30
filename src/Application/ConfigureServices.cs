using Microsoft.Extensions.DependencyInjection;
using Mediator;

namespace Application;

public static class ConfigureServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediator((MediatorOptions options) =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            // Only available from v3:
            options.GenerateTypesAsInternal = true;
            options.NotificationPublisherType = typeof(Mediator.ForeachAwaitPublisher);
        });

        return services;
    }
}
