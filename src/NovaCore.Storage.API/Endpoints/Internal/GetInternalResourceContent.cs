using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Storage.API.Endpoints.Common;
using NovaCore.Storage.Application.Abstractions.Security;
using NovaCore.Storage.Application.Features.Resources.Queries.OpenResourceContent;

namespace NovaCore.Storage.API.Endpoints.Internal;

public sealed class GetInternalResourceContentEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Internal Resource Content API",
        "",
        "## User story",
        "As a backend service, I stream a resource I only know by `resourceId`, without touching storage.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.read` and a service token (claim `service_name`).",
        "- The tenant comes from the token, so a service reads only the tenant it acts for.",
        "- Streams the content and answers `Range: bytes=from-to` with 206.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/internal/resources/{resourceId:guid}/content", async (
            [FromRoute] Guid resourceId,
            [FromQuery] string? variant,
            HttpContext context,
            [FromServices] ICallerContext caller,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            if (!caller.IsService)
                throw new ForbiddenException("Only service tokens may use internal endpoints.");

            var range = ContentResponses.ParseRange(context.Request);
            var query = new OpenResourceContentQuery(resourceId, variant, range);
            var result = await sender.Send(query, ct);
            return ContentResponses.Stream(
                context,
                result,
                range,
                false);
        })
        .WithTags("Internal")
        .RequirePermissions(StoragePermissions.ResourcesRead)
        .WithSummary("Storage_GetInternalResourceContent")
        .WithDisplayName("Get Internal Resource Content API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status206PartialContent);
    }
}
