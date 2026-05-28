using CounterpartyService.Actions;
using CounterpartyService.Options;
using CounterpartyService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CounterpartyService;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCounterpartyService(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<ICounterpartySoapService, CounterpartySoapService>();
        services.AddSingleton<IFileMessageWriter, FileMessageWriter>();

        services.Configure<ServerOptions>(configuration.GetSection("Server"));
        services.Configure<SoapEndpointOptions>(configuration.GetSection("Server:SoapEndpoint"));
        
        return services;
    }
}
