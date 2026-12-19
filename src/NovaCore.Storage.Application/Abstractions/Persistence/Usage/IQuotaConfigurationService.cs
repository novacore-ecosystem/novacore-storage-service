using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Application.Abstractions.Persistence.Usage;

public interface IQuotaConfigurationService
{
    /// <summary>
    /// Reads the limits that apply to a tenant or one of its apps
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null for the whole tenant</param>
    /// <returns>The limits and the bytes used under them</returns>
    Task<QuotaConfigurationDto> GetAsync(
        Guid tenantId,
        Guid? appId,
        CancellationToken ct = default);

    /// <summary>
    /// Changes the given limits and keeps the others; a scope without its own row starts from the defaults
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null for the whole tenant</param>
    /// <param name="quotaBytes">Total bytes allowed; null keeps the current value</param>
    /// <param name="maxFileSizeBytes">Largest single file; null keeps the current value</param>
    Task PatchAsync(
        Guid tenantId,
        Guid? appId,
        long? quotaBytes,
        long? maxFileSizeBytes,
        CancellationToken ct = default);

    /// <summary>
    /// Drops the limits of a scope so the defaults apply again
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null for the whole tenant</param>
    Task ResetAsync(
        Guid tenantId,
        Guid? appId,
        CancellationToken ct = default);

    /// <summary>
    /// Summarizes capacity, allocation and usage of every tenant that has limits or files
    /// </summary>
    /// <returns>The overview</returns>
    Task<StoragePlatformOverviewDto> GetPlatformOverviewAsync(CancellationToken ct = default);
}
