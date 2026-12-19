namespace NovaCore.Storage.Application.Features.Usage.DTOs;

public sealed record UsageSummaryDto(
    long TotalResourceCount,
    long TotalOriginalSize,
    long TotalVariantSize,
    long TotalPhysicalSize,
    DateTime UpdatedAt);
