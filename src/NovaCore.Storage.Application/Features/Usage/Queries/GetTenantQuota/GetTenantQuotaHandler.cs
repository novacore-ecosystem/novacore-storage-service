using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Common.Permissions;
using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Application.Features.Usage.Queries.GetTenantQuota;

public sealed class GetTenantQuotaHandler(
    ICurrentUserService currentUser,
    IQuotaConfigurationService quotaConfigurationService) : IQueryHandler<GetTenantQuotaQuery, QuotaConfigurationDto>
{
    public async Task<QuotaConfigurationDto> Handle(
        GetTenantQuotaQuery request,
        CancellationToken ct = default)
    {
        var canCrossTenants = PermissionExpression.IsGranted(
            currentUser.GetPermissions(),
            StoragePermissions.CrossTenant);
        if (!canCrossTenants)
            throw new ForbiddenException("Reading the limits of a tenant needs an explicit grant.");

        var quota = await quotaConfigurationService.GetAsync(
            request.TenantId,
            request.AppId,
            ct);

        return quota;
    }
}
