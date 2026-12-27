using Microsoft.Extensions.Options;

using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Configuration;
using NovaCore.Storage.Application.Features.Usage.DTOs;
using NovaCore.Storage.Domain.Storage.Enums;
using NovaCore.Storage.Domain.Usage.Enums;

namespace NovaCore.Storage.Persistence.Contexts.Usage;

public sealed class QuotaConfigurationService(
    StorageDbContext context,
    IOptions<StorageLimitsOptions> limits,
    TimeProvider timeProvider) : IQuotaConfigurationService, IPersistenceService
{
    public async Task<QuotaConfigurationDto> GetAsync(
        Guid tenantId,
        Guid? appId,
        CancellationToken ct = default)
    {
        var configuration = await context.QuotaConfigurations
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId && x.AppId == appId,
                ct);

        var objects = context.StorageObjects
            .IgnoreQueryFilters()
            .Where(x => x.TenantId == tenantId && x.Status == StorageObjectStatus.Stored);
        if (appId is not null)
            objects = objects.Where(x => context.Resources.IgnoreQueryFilters().Any(r => r.Id == x.ResourceId && r.AppId == appId));
        var used = await objects.SumAsync(x => (long?)x.Size, ct) ?? 0;

        return new QuotaConfigurationDto(
            tenantId,
            appId,
            configuration?.QuotaBytes ?? limits.Value.DefaultQuotaBytes,
            configuration?.MaxFileSizeBytes ?? limits.Value.DefaultMaxFileSizeBytes,
            configuration is null,
            used);
    }

    public async Task PatchAsync(
        Guid tenantId,
        Guid? appId,
        long? quotaBytes,
        long? maxFileSizeBytes,
        CancellationToken ct = default)
    {
        // A user transaction must run inside the retry strategy of the provider
        var strategy = context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(
            token => ApplyLimitsAsync(
                tenantId,
                appId,
                quotaBytes,
                maxFileSizeBytes,
                token),
            ct);
    }

    private async Task ApplyLimitsAsync(
        Guid tenantId,
        Guid? appId,
        long? quotaBytes,
        long? maxFileSizeBytes,
        CancellationToken ct)
    {
        context.ChangeTracker.Clear();
        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        // Same lock as the upload reservation, so a limit never changes in the middle of a check
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({tenantId.ToString()}, 0))",
            ct);

        var configuration = await context.QuotaConfigurations.IgnoreQueryFilters().FirstOrDefaultAsync(
            x => x.TenantId == tenantId && x.AppId == appId,
            ct);
        if (configuration is null)
        {
            var created = StorageQuotaConfiguration.Create(
                tenantId,
                appId,
                quotaBytes ?? limits.Value.DefaultQuotaBytes,
                maxFileSizeBytes ?? limits.Value.DefaultMaxFileSizeBytes);
            await context.QuotaConfigurations.AddAsync(created, ct);
        }
        else
        {
            configuration.ChangeLimits(
                quotaBytes ?? configuration.QuotaBytes,
                maxFileSizeBytes ?? configuration.MaxFileSizeBytes);
        }

        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    public async Task ResetAsync(
        Guid tenantId,
        Guid? appId,
        CancellationToken ct = default)
    {
        await context.QuotaConfigurations
            .IgnoreQueryFilters()
            .Where(x => x.TenantId == tenantId && x.AppId == appId)
            .ExecuteDeleteAsync(ct);
    }

    public async Task<StoragePlatformOverviewDto> GetPlatformOverviewAsync(CancellationToken ct = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var configurations = await context.QuotaConfigurations
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.AppId == null)
            .ToDictionaryAsync(x => x.TenantId, ct);
        var used = await context.StorageObjects
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.Status == StorageObjectStatus.Stored)
            .GroupBy(x => x.TenantId)
            .Select(g => new { TenantId = g.Key, Bytes = g.Sum(x => x.Size) })
            .ToDictionaryAsync(x => x.TenantId, x => x.Bytes, ct);
        var reserved = await context.UsageReservations
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.Status == ReservationStatus.Reserved && x.ExpiresAt > now)
            .SumAsync(x => (long?)x.Bytes, ct) ?? 0;

        var tenantIds = configurations.Keys
            .Union(used.Keys)
            .ToArray();
        var tenants = tenantIds
            .Select(id => new TenantStorageDto(
                id,
                configurations.TryGetValue(id, out var configuration)
                    ? configuration.QuotaBytes
                    : limits.Value.DefaultQuotaBytes,
                used.GetValueOrDefault(id),
                !configurations.ContainsKey(id)))
            .OrderByDescending(x => x.UsedBytes)
            .ToArray();

        return new StoragePlatformOverviewDto(
            limits.Value.PlatformCapacityBytes,
            limits.Value.DefaultQuotaBytes,
            limits.Value.DefaultMaxFileSizeBytes,
            tenants.Sum(x => x.QuotaBytes),
            tenants.Sum(x => x.UsedBytes),
            reserved,
            tenants);
    }
}
