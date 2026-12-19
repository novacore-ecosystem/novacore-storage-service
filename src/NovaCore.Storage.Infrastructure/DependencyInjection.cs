using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.BuildingBlock.Infrastructure.Extensions;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Abstractions.Usage;
using NovaCore.Storage.Infrastructure.BackgroundJobs;
using NovaCore.Storage.Infrastructure.ImageProcessing;
using NovaCore.Storage.Infrastructure.ReadModels;
using NovaCore.Storage.Infrastructure.StorageProviders.MinIO;
using NovaCore.Storage.Infrastructure.Tenancy;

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
        services
            .AddAppLogger()
            .AddTenancy(configuration)
            .AddObjectStorage(configuration)
            .AddImageProcessing()
            .AddUsageReadModel(configuration);

        return services;
    }

    /// <summary>
    /// Registers the object storage provider
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddObjectStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = configuration
            .GetSection(MinioOptions.SectionName)
            .Get<MinioOptions>() ?? new();
        var isComplete = Uri.IsWellFormedUriString(options.Endpoint, UriKind.Absolute)
            && !string.IsNullOrWhiteSpace(options.AccessKey)
            && !string.IsNullOrWhiteSpace(options.SecretKey);
        if (!isComplete)
            throw new InvalidOperationException("Minio needs Endpoint (absolute URL), AccessKey and SecretKey.");

        services.Configure<MinioOptions>(configuration.GetSection(MinioOptions.SectionName));
        services.AddSingleton<IObjectStorage, MinioObjectStorage>();

        return services;
    }

    /// <summary>
    /// Registers image processing
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddImageProcessing(
        this IServiceCollection services)
        => services.AddSingleton<IImageProcessor, SkiaImageProcessor>();

    /// <summary>
    /// Registers the usage read model and the worker that feeds it; off means no-op
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddUsageReadModel(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = configuration
            .GetSection(MongoUsageOptions.SectionName)
            .Get<MongoUsageOptions>() ?? new();
        if (!options.Enabled)
        {
            services.AddSingleton<IUsageSummaryReadService, DisabledUsageSummaryReadService>();

            return services;
        }

        if (string.IsNullOrWhiteSpace(options.ConnectionString))
            throw new InvalidOperationException("MongoUsage:ConnectionString is required when MongoUsage is enabled.");

        services.Configure<MongoUsageOptions>(configuration.GetSection(MongoUsageOptions.SectionName));
        services.AddSingleton<IMongoClient>(_ => new MongoClient(options.ConnectionString));
        services.AddSingleton(provider => provider
            .GetRequiredService<IMongoClient>()
            .GetDatabase(options.Database));
        services.AddSingleton<MongoUsageProjection>();
        services.AddSingleton<IUsageProjection>(provider => provider.GetRequiredService<MongoUsageProjection>());
        services.AddSingleton<IUsageSummaryReadService>(provider => provider.GetRequiredService<MongoUsageProjection>());
        services.AddHostedService<UsageOutboxWorker>();

        return services;
    }
}
