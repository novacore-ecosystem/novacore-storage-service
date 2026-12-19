using NovaCore.Storage.Application.Abstractions.Usage;
using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Infrastructure.ReadModels;

/// <summary>
/// Stands in for the usage read model when it is turned off
/// </summary>
public sealed class DisabledUsageSummaryReadService(TimeProvider timeProvider) : IUsageSummaryReadService
{
    public Task<UsageOverviewDto> GetAsync(
        Guid tenantId,
        Guid? appId,
        Guid? userId,
        CancellationToken ct = default)
    {
        var empty = new UsageSummaryDto(
            0,
            0,
            0,
            0,
            timeProvider.GetUtcNow().UtcDateTime);

        return Task.FromResult(new UsageOverviewDto(empty, []));
    }
}
