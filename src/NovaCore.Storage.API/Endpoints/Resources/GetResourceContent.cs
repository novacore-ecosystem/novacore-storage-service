using NovaCore.Storage.API.Endpoints.Common;
using NovaCore.Storage.Application.Features.Resources.Queries.OpenResourceContent;

namespace NovaCore.Storage.API.Endpoints.Resources;

public sealed class GetResourceContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Resource Content API",
        "",
        "## User story",
        "As a caller, I view or download the bytes of a resource, whole or by byte range.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.read`.",
        "- Streams the content; send `Range: bytes=from-to` for a partial response (206).",
        "- `variant` picks a generated rendition such as `thumbnail`; leave it out for the original.",
        "- `download=true` asks the browser to save the file instead of showing it.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/storage/resources/{resourceId:guid}/content", async (
            [FromRoute] Guid resourceId,
            [FromQuery] string? variant,
            [FromQuery] bool? download,
            HttpContext context,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var range = ContentResponses.ParseRange(context.Request);
            var query = new OpenResourceContentQuery(resourceId, variant, range);
            var result = await sender.Send(query, ct);
            return ContentResponses.Stream(
                context,
                result,
                range,
                download ?? false);
        })
        .WithTags("Resources")
        .RequirePermissions(StoragePermissions.ResourcesRead)
        .WithSummary("Storage_GetResourceContent")
        .WithDisplayName("Get Resource Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status206PartialContent);
    }
}
