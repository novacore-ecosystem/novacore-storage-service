using NovaCore.Storage.Application.Features.Usage.Commands.ResetTenantQuota;

namespace NovaCore.Storage.API.Endpoints.Admin;

public sealed class ResetTenantQuotaEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Reset Tenant Quota API",
        "",
        "## User story",
        "As a platform operator, I drop the storage limits of a tenant or of one of its apps so the platform defaults apply.",
        "",
        "## Notes",
        "- Requires permissions `storage.quota.manage` and `storage.cross-tenant`.",
        "- Route values: `tenantId`. Query values: `appId` for an app limit; without it the tenant limit.",
        "- Nothing happens when the scope has no limit of its own.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/storage/tenants/{tenantId:guid}/quota", async (
            [FromRoute] Guid tenantId,
            [FromQuery] Guid? appId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new ResetTenantQuotaCommand(tenantId, appId);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(tenantId);
        })
        .WithTags("Storage (Admin)")
        .RequirePermissions(StoragePermissions.QuotaManage)
        .WithSummary("Storage_ResetTenantQuota")
        .WithDisplayName("Reset Tenant Quota API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
