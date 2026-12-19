namespace NovaCore.Storage.Application.Features.Usage.DTOs;

public sealed record StoragePlatformOverviewDto(
    long PlatformCapacityBytes,
    long DefaultQuotaBytes,
    long DefaultMaxFileSizeBytes,
    long AllocatedBytes,
    long UsedBytes,
    long ReservedBytes,
    IReadOnlyList<TenantStorageDto> Tenants);
