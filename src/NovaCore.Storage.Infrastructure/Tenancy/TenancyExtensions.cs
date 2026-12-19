using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;
using NovaCore.BuildingBlock.MultiTenancy;
using NovaCore.BuildingBlock.MultiTenancy.Configuration;
using NovaCore.BuildingBlock.MultiTenancy.Grpc;
using NovaCore.BuildingBlock.MultiTenancy.Grpc.Configuration;

namespace NovaCore.Storage.Infrastructure.Tenancy;

public static class TenancyExtensions
{
    /// <summary>
    /// Registers multi-tenancy where every request must carry a tenant
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddTenancy(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(TenancySettings.Section);
        var settings = section.Get<TenancySettings>() ?? new();

        var options = new MultiTenancyOptions
        {
            ServiceName = ServiceName,
            Mode = TenantMode.Required,
        };
        if (!settings.Enabled)
            section.GetSection("Tenants").Bind(options.Tenants);

        services.AddMultiTenancy(options);
        if (settings.Enabled)
            services.AddTenantStore(configuration, settings);

        return services;
    }

    /// <summary>Code of this service in the tenant catalog</summary>
    internal const string ServiceName = "storage-service";

    /// <summary>
    /// Reads tenants from the tenant service
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="settings">Tenancy settings</param>
    private static void AddTenantStore(
        this IServiceCollection services,
        IConfiguration configuration,
        TenancySettings settings)
    {
        var key = SecretCipher.ParseKey(
            configuration["Encryption:DistributionKey"]);
        var options = new GrpcTenantStoreOptions
        {
            Address = settings.TenantServiceAddress,
            ServiceKey = settings.ServiceKey,
            DecryptSecret = cipher => SecretCipher.Decrypt(cipher, key),
        };
        services.AddGrpcTenantStore(options);
    }
}
