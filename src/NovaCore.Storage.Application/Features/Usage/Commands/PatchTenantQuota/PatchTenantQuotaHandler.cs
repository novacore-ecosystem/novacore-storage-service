using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Common.Permissions;

namespace NovaCore.Storage.Application.Features.Usage.Commands.PatchTenantQuota;

public sealed class PatchTenantQuotaHandler(
    ICurrentUserService currentUser,
    IQuotaConfigurationService quotaConfigurationService) : ICommandHandler<PatchTenantQuotaCommand>
{
    public async Task Handle(
        PatchTenantQuotaCommand request,
        CancellationToken ct = default)
    {
        var canCrossTenants = currentUser.GetPermissions().Contains(StoragePermissions.CrossTenant);
        if (!canCrossTenants)
            throw new ForbiddenException("Changing the limits of a tenant needs an explicit grant.");

        await quotaConfigurationService.PatchAsync(
            request.TenantId,
            request.AppId,
            request.QuotaBytes,
            request.MaxFileSizeBytes,
            ct);
    }
}
