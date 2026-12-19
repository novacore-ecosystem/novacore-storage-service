using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Application.Features.Usage.Queries.GetUsageOverview;

public sealed record GetUsageOverviewQuery(
    Guid? AppId,
    Guid? UserId) : IQuery<UsageOverviewDto>;
