using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Common.Permissions;
using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Application.Features.Usage.Queries.GetStoragePlatformOverview;

public sealed class GetStoragePlatformOverviewHandler(
    ICurrentUserService currentUser,
    IQuotaConfigurationService quotaConfigurationService) : IQueryHandler<GetStoragePlatformOverviewQuery, StoragePlatformOverviewDto>
{
    public async Task<StoragePlatformOverviewDto> Handle(
        GetStoragePlatformOverviewQuery request,
        CancellationToken ct = default)
    {
        var canCrossTenants = PermissionExpression.IsGranted(
            currentUser.GetPermissions(),
            StoragePermissions.CrossTenant);
        if (!canCrossTenants)
            throw new ForbiddenException("Reading the storage of every tenant needs an explicit grant.");

        var overview = await quotaConfigurationService.GetPlatformOverviewAsync(ct);

        return overview;
    }
}
