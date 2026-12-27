using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Common.Permissions;

namespace NovaCore.Storage.Application.Features.Usage.Commands.ResetTenantQuota;

public sealed class ResetTenantQuotaHandler(
    ICurrentUserService currentUser,
    IQuotaConfigurationService quotaConfigurationService) : ICommandHandler<ResetTenantQuotaCommand>
{
    public async Task Handle(
        ResetTenantQuotaCommand request,
        CancellationToken ct = default)
    {
        var canCrossTenants = PermissionExpression.IsGranted(
            currentUser.GetPermissions(),
            StoragePermissions.CrossTenant);
        if (!canCrossTenants)
            throw new ForbiddenException("Resetting the limits of a tenant needs an explicit grant.");

        await quotaConfigurationService.ResetAsync(
            request.TenantId,
            request.AppId,
            ct);
    }
}
