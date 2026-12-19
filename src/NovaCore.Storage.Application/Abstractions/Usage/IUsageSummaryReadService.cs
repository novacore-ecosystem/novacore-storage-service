using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Application.Abstractions.Usage;

public interface IUsageSummaryReadService
{
    /// <summary>
    /// Reads the usage summary of a tenant, an app or a user
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id; null means the whole tenant</param>
    /// <param name="userId">User id; null means no user filter</param>
    /// <returns>The overview; zeros when nothing was recorded yet</returns>
    Task<UsageOverviewDto> GetAsync(
        Guid tenantId,
        Guid? appId,
        Guid? userId,
        CancellationToken ct = default);
}
