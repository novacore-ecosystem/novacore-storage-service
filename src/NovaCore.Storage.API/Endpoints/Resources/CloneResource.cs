using NovaCore.Storage.Application.Features.Resources.Commands.CloneResource;

namespace NovaCore.Storage.API.Endpoints.Resources;

public sealed record CloneResourceRequest(
    Guid? TargetTenantId,
    Guid? TargetAppId,
    Guid TargetOwnerId,
    OwnerType TargetOwnerType);

public sealed class CloneResourceEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Clone Resource API",
        "",
        "## User story",
        "As a caller, I make an independent physical copy of a resource for another owner, app or tenant.",
        "",
        "## Notes",
        "- Requires permission `storage.resources.write`.",
        "- The copy has its own `resourceId`, counts against the target quota and is stored separately.",
        "- A different `targetTenantId` also needs permission `storage.cross-tenant`.",
        "- Referencing without copying needs no call: keep the same `resourceId`.",
        "",
        "## Values",
        "- `targetOwnerType`: `User`, `Tenant`, `Service`, `App`",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/storage/resources/{resourceId:guid}/clone", async (
            [FromRoute] Guid resourceId,
            [FromBody] CloneResourceRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new CloneResourceCommand(
                resourceId,
                request.TargetTenantId,
                request.TargetAppId,
                request.TargetOwnerId,
                request.TargetOwnerType);
            var response = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(response);
        })
        .WithTags("Resources")
        .RequirePermissions(StoragePermissions.ResourcesWrite)
        .WithSummary("Storage_CloneResource")
        .WithDisplayName("Clone Resource API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
