namespace NovaCore.Storage.Application.Features.Usage.DTOs;

public sealed record TenantStorageDto(
    Guid TenantId,
    long QuotaBytes,
    long UsedBytes,
    bool IsDefault);
