namespace NovaCore.Storage.Application.Features.Usage.Commands.PatchTenantQuota;

public sealed record PatchTenantQuotaCommand(
    Guid TenantId,
    Guid? AppId,
    long? QuotaBytes,
    long? MaxFileSizeBytes) : ICommand;
