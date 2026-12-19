using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Common;

namespace NovaCore.Storage.Application.Features.Usage.Queries.CheckQuota;

public sealed class CheckQuotaHandler(
    ICurrentTenant currentTenant,
    IQuotaService quotaService) : IQueryHandler<CheckQuotaQuery, QuotaEvaluation>
{
    public async Task<QuotaEvaluation> Handle(
        CheckQuotaQuery request,
        CancellationToken ct = default)
    {
        var sizes = request.Files
            .Select(f => f.Size)
            .ToArray();

        var evaluation = await quotaService.CheckAsync(
            currentTenant.GetRequiredId(),
            request.AppId,
            sizes,
            ct);

        return evaluation;
    }
}
