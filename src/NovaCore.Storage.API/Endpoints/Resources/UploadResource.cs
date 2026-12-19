using NovaCore.Storage.Application.Features.Resources.Commands.UploadResource;

namespace NovaCore.Storage.API.Endpoints.Resources;

public sealed record UploadResourceRequest(
    IFormFile File,
    Guid? AppId,
    Guid? OwnerId,
    OwnerType? OwnerType,
    ResourceType Type,
    string Category,
    ResourceVisibility? Visibility);

public sealed class UploadResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Upload Resource API",
        "",
        "## User story",
        "As a caller, I upload a file once and get a stable `resourceId` to reference it from any service.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.write`; the tenant comes from the token.",
        "- Send `multipart/form-data` with the `file` part and the fields below.",
        "- `appId` is optional; leave it out for a resource that is not managed by app.",
        "- `ownerId` defaults to the calling user; a service caller must send it.",
        "- The size is checked against the quota and the maximum file size before bytes are stored.",
        "- Images get generated variants (thumbnail and medium, or small, medium and large for `avatars`).",
        "",
        "## Values",
        "- `type`: `Document`, `Image`, `Video`, `Audio`, `Archive`, `Export`, `Other`",
        "- `ownerType`: `User`, `Tenant`, `Service`, `App` (default `User`)",
        "- `visibility`: `Private`, `Public` (default `Private`)",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/storage/resources", async (
            [FromForm] UploadResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new UploadResourceCommand(
                request.AppId,
                request.OwnerId,
                request.OwnerType ?? OwnerType.User,
                request.Type,
                request.Category,
                request.File.FileName,
                request.File.ContentType,
                request.Visibility ?? ResourceVisibility.Private,
                request.File.Length,
                request.File.OpenReadStream());
            var response = await sender.Send(command, ct);
            return ApiResponse<UploadResourceResult>.Ok(response);
        })
        .DisableAntiforgery()
        .WithTags("Resources")
        .RequirePermissions(StoragePermissions.ResourcesWrite)
        .WithSummary("Storage_UploadResource")
        .WithDisplayName("Upload Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<UploadResourceResult>>();
    }
}
