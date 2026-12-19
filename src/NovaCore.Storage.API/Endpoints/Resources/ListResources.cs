using NovaCore.Storage.Application.Features.Resources.DTOs;
using NovaCore.Storage.Application.Features.Resources.Queries.ListResources;

namespace NovaCore.Storage.API.Endpoints.Resources;

public sealed class ListResourcesEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Resources API",
        "",
        "## User story",
        "As a caller, I page through the resources of my tenant, optionally narrowed to one app.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.read`.",
        "- Without `appId` every resource of the tenant is listed, managed by app or not.",
        "- `pageSize` is 1 to 100.",
        "",
        "## Values",
        "- `type`: `Document`, `Image`, `Video`, `Audio`, `Archive`, `Export`, `Other`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/storage/resources", async (
            [FromQuery] Guid? appId,
            [FromQuery] Guid? ownerId,
            [FromQuery] ResourceType? type,
            [FromQuery] Guid? folderId,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListResourcesQuery(
                appId,
                ownerId,
                type,
                folderId,
                pageNumber ?? 1,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<ResourceDto>>.Ok(response);
        })
        .WithTags("Resources")
        .RequirePermissions(StoragePermissions.ResourcesRead)
        .WithSummary("Storage_ListResources")
        .WithDisplayName("List Resources API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<ResourceDto>>>();
    }
}
