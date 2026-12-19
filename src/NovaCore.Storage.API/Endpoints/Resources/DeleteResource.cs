using NovaCore.Storage.Application.Features.Resources.Commands.DeleteResource;

namespace NovaCore.Storage.API.Endpoints.Resources;

public sealed class DeleteResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Resource API",
        "",
        "## User story",
        "As a caller, I delete a resource and free its storage.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.delete`.",
        "- The resource disappears at once; stored objects and variants are removed from the provider afterwards.",
        "- Callers that keep this `resourceId` must drop it themselves.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/storage/resources/{resourceId:guid}", async (
            [FromRoute] Guid resourceId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteResourceCommand(resourceId);
            await sender.Send(command, ct);
            return ApiResponse<object>.Ok(new { });
        })
        .WithTags("Resources")
        .RequirePermissions(StoragePermissions.ResourcesDelete)
        .WithSummary("Storage_DeleteResource")
        .WithDisplayName("Delete Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<object>>();
    }
}
