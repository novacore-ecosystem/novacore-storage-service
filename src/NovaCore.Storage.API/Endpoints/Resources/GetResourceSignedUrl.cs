using NovaCore.Storage.Application.Features.Resources.Queries.GetSignedUrl;

namespace NovaCore.Storage.API.Endpoints.Resources;

public sealed class GetResourceSignedUrlEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Resource Signed URL API",
        "",
        "## User story",
        "As a browser client, I get a temporary address to load a resource directly from storage.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.read`.",
        "- The address expires after `lifetimeSeconds` (30 to 3600, default 300); never store it, keep the `resourceId`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/storage/resources/{resourceId:guid}/signed-url", async (
            [FromRoute] Guid resourceId,
            [FromQuery] string? variant,
            [FromQuery] int? lifetimeSeconds,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetSignedUrlQuery(
                resourceId,
                variant,
                lifetimeSeconds ?? 300);
            var response = await sender.Send(query, ct);
            return ApiResponse<SignedUrlResult>.Ok(response);
        })
        .WithTags("Resources")
        .RequirePermissions(StoragePermissions.ResourcesRead)
        .WithSummary("Storage_GetResourceSignedUrl")
        .WithDisplayName("Get Resource Signed URL API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<SignedUrlResult>>();
    }
}
