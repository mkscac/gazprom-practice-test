using Microsoft.Extensions.DependencyInjection;

namespace CounterpartyService;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<CounterpartyPortType, CounterpartySoapService>();
        return services;
    }
}