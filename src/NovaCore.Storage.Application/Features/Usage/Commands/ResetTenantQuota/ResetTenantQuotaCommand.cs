namespace NovaCore.Storage.Application.Features.Usage.Commands.ResetTenantQuota;

public sealed record ResetTenantQuotaCommand(
    Guid TenantId,
    Guid? AppId) : ICommand;
