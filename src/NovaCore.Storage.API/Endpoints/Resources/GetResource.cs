using NovaCore.Storage.Application.Features.Resources.DTOs;
using NovaCore.Storage.Application.Features.Resources.Queries.GetResource;

namespace NovaCore.Storage.API.Endpoints.Resources;

public sealed class GetResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Resource API",
        "",
        "## User story",
        "As a caller, I read the metadata of one resource by its `resourceId`.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.read`.",
        "- Physical locations are never returned.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/storage/resources/{resourceId:guid}", async (
            [FromRoute] Guid resourceId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetResourceQuery(resourceId);
            var response = await sender.Send(query, ct);
            return ApiResponse<ResourceDto>.Ok(response);
        })
        .WithTags("Resources")
        .RequirePermissions(StoragePermissions.ResourcesRead)
        .WithSummary("Storage_GetResource")
        .WithDisplayName("Get Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<ResourceDto>>();
    }
}
