using NovaCore.Storage.Application.Features.Usage.DTOs;
using NovaCore.Storage.Application.Features.Usage.Queries.GetTenantQuota;

namespace NovaCore.Storage.API.Endpoints.Admin;

public sealed class GetTenantQuotaEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Tenant Quota API",
        "",
        "## User story",
        "As a platform operator, I read the storage limits of a tenant or of one of its apps and how much they use.",
        "",
        "## Notes",
        "- Requires permissions `storage.usage.read` and `storage.cross-tenant`.",
        "- Route values: `tenantId`. Query values: `appId` for an app limit; without it the tenant limit.",
        "- `isDefault` is true when the scope has no limit of its own and the platform defaults apply.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/storage/tenants/{tenantId:guid}/quota", async (
            [FromRoute] Guid tenantId,
            [FromQuery] Guid? appId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetTenantQuotaQuery(tenantId, appId);
            var response = await sender.Send(query, ct);
            return ApiResponse<QuotaConfigurationDto>.Ok(response);
        })
        .WithTags("Storage (Admin)")
        .RequirePermissions(StoragePermissions.UsageRead)
        .WithSummary("Storage_GetTenantQuota")
        .WithDisplayName("Get Tenant Quota API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<QuotaConfigurationDto>>();
    }
}
