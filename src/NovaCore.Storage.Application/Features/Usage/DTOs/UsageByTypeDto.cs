namespace NovaCore.Storage.Application.Features.Usage.DTOs;

public sealed record UsageByTypeDto(
    ResourceType ResourceType,
    UsageSummaryDto Usage);
