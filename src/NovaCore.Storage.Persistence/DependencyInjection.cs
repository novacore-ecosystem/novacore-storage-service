using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Extensions;
using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;
using NovaCore.Storage.Application.Configuration;
using NovaCore.Storage.Persistence.Engine.UnitOfWork;

using Npgsql;

using OpenTelemetry.Trace;

namespace NovaCore.Storage.Persistence;

public static class DependencyInjection
{
    /// <summary>
    /// Registers database access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddDatabaseContext(configuration)
            .AddPersistenceServices()
            .AddUnitOfWork();

        services
            .AddOptions<StorageLimitsOptions>()
            .Bind(configuration.GetSection(StorageLimitsOptions.SectionName));

        return services;
    }

    /// <summary>
    /// Traces database calls
    /// </summary>
    /// <param name="builder">Tracer builder</param>
    /// <returns>The same builder</returns>
    public static TracerProviderBuilder AddPersistenceTracing(
        this TracerProviderBuilder builder)
        => builder.AddNpgsql();

    /// <summary>
    /// Registers the context of this service
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddDatabaseContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        services.AddPostgreSqlDbContext<StorageDbContext>(connectionString);

        return services;
    }

    /// <summary>
    /// Registers read and write services
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddPersistenceServices(
        this IServiceCollection services)
        => services.AddScopedByInterface(
            typeof(IPersistenceService),
            typeof(StorageDbContext));

    /// <summary>
    /// Registers the unit of work
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUnitOfWork(
        this IServiceCollection services)
        => services.AddScoped<IUnitOfWork, StorageUnitOfWork>();
}
