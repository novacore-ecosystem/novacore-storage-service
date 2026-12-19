using NovaCore.Storage.Application.Features.Usage.DTOs;
using NovaCore.Storage.Application.Features.Usage.Queries.GetStoragePlatformOverview;

namespace NovaCore.Storage.API.Endpoints.Admin;

public sealed class GetStoragePlatformOverviewEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Storage Platform Overview API",
        "",
        "## User story",
        "As a platform operator, I see how much storage is allocated and used across tenants, against the capacity of the platform.",
        "",
        "## Notes",
        "- Requires permissions `storage.usage.read` and `storage.cross-tenant`.",
        "- Lists tenants that have their own limit or stored files; a tenant without either is not listed and gets the defaults when it first uploads.",
        "- `allocatedBytes` adds the effective quota of the listed tenants; `platformCapacityBytes` is 0 when no capacity is configured.",
        "- `usedBytes` counts stored files; `reservedBytes` counts capacity held by uploads in progress.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/storage/overview", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetStoragePlatformOverviewQuery();
            var response = await sender.Send(query, ct);
            return ApiResponse<StoragePlatformOverviewDto>.Ok(response);
        })
        .WithTags("Storage (Admin)")
        .RequirePermissions(StoragePermissions.UsageRead)
        .WithSummary("Storage_GetStoragePlatformOverview")
        .WithDisplayName("Get Storage Platform Overview API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<StoragePlatformOverviewDto>>();
    }
}
