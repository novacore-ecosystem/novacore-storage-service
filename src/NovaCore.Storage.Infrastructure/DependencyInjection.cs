using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Infrastructure.Extensions;

namespace NovaCore.Storage.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers external concerns of the API
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAppLogger();

        return services;
    }
}
