using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Usage;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Application.Features.Usage.Queries.GetUsageOverview;

public sealed class GetUsageOverviewHandler(
    ICurrentTenant currentTenant,
    IUsageSummaryReadService summaryReadService) : IQueryHandler<GetUsageOverviewQuery, UsageOverviewDto>
{
    public async Task<UsageOverviewDto> Handle(
        GetUsageOverviewQuery request,
        CancellationToken ct = default)
    {
        var overview = await summaryReadService.GetAsync(
            currentTenant.GetRequiredId(),
            request.AppId,
            request.UserId,
            ct);

        return overview;
    }
}
