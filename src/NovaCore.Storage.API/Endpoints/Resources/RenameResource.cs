using NovaCore.Storage.Application.Features.Resources.Commands.RenameResource;

namespace NovaCore.Storage.API.Endpoints.Resources;

public sealed record RenameResourceRequest(string FileName);

public sealed class RenameResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Rename Resource API",
        "",
        "## User story",
        "As a caller, I change the file name kept with a resource.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.write`.",
        "- Only metadata changes; stored objects keep their keys.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/storage/resources/{resourceId:guid}/name", async (
            [FromRoute] Guid resourceId,
            [FromBody] RenameResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RenameResourceCommand(resourceId, request.FileName);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok(new { });
        })
        .WithTags("Resources")
        .RequirePermissions(StoragePermissions.ResourcesWrite)
        .WithSummary("Storage_RenameResource")
        .WithDisplayName("Rename Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
