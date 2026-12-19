using NovaCore.Storage.Application.Features.Usage.Commands.PatchTenantQuota;

namespace NovaCore.Storage.API.Endpoints.Admin;

public sealed record PatchTenantQuotaRequest(
    long? QuotaBytes,
    long? MaxFileSizeBytes);

public sealed class PatchTenantQuotaEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Patch Tenant Quota API",
        "",
        "## User story",
        "As a platform operator, I change the storage limits of a tenant or of one of its apps without sending both values.",
        "",
        "## Notes",
        "- Requires permissions `storage.quota.manage` and `storage.cross-tenant`.",
        "- Route values: `tenantId`. Query values: `appId` for an app limit; without it the tenant limit.",
        "- `quotaBytes` is the total allowed and `maxFileSizeBytes` the largest single file, both in bytes and greater than zero.",
        "- A value that is not sent or is null keeps its current value; a scope without a limit starts from the platform defaults.",
        "- The largest file cannot exceed the quota. Lowering the quota under the current usage blocks new uploads but removes nothing.",
        "- Use the reset endpoint to go back to the defaults.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPatch("/admin/storage/tenants/{tenantId:guid}/quota", async (
            [FromRoute] Guid tenantId,
            [FromQuery] Guid? appId,
            [FromBody] PatchTenantQuotaRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new PatchTenantQuotaCommand(
                tenantId,
                appId,
                request.QuotaBytes,
                request.MaxFileSizeBytes);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(tenantId);
        })
        .WithTags("Storage (Admin)")
        .RequirePermissions(StoragePermissions.QuotaManage)
        .WithSummary("Storage_PatchTenantQuota")
        .WithDisplayName("Patch Tenant Quota API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
