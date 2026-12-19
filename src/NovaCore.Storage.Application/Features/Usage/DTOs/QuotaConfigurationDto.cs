namespace NovaCore.Storage.Application.Features.Usage.DTOs;

public sealed record QuotaConfigurationDto(
    Guid TenantId,
    Guid? AppId,
    long QuotaBytes,
    long MaxFileSizeBytes,
    bool IsDefault,
    long UsedBytes);
