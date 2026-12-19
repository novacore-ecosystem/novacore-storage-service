using NovaCore.Storage.Application.Features.Usage.DTOs;
using NovaCore.Storage.Application.Features.Usage.Queries.GetUsageOverview;

namespace NovaCore.Storage.API.Endpoints.Usage;

public sealed class GetUsageOverviewEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Usage Overview API",
        "",
        "## User story",
        "As a dashboard, I show how much storage a tenant, an app or a user uses, split by resource type.",
        "",
        "## Notes",
        "- Requires permission `storage.usage.read`.",
        "- Figures come from a summary that trails writes by a few seconds; quota enforcement never reads it.",
        "- Without `appId` the whole tenant is summarized; `userId` narrows to one user.",
        "- Physical size counts original and variant bytes.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/storage/usage", async (
            [FromQuery] Guid? appId,
            [FromQuery] Guid? userId,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetUsageOverviewQuery(appId, userId);
            var response = await sender.Send(query, ct);
            return ApiResponse<UsageOverviewDto>.Ok(response);
        })
        .WithTags("Usage")
        .RequirePermissions(StoragePermissions.UsageRead)
        .WithSummary("Storage_GetUsageOverview")
        .WithDisplayName("Get Usage Overview API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<UsageOverviewDto>>();
    }
}
