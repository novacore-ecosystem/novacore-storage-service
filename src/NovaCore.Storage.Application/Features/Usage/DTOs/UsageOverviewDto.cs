namespace NovaCore.Storage.Application.Features.Usage.DTOs;

public sealed record UsageOverviewDto(
    UsageSummaryDto Summary,
    IReadOnlyList<UsageByTypeDto> ByType);
