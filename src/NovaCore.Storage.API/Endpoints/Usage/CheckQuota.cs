using NovaCore.Storage.Application.Features.Usage.Queries.CheckQuota;
using NovaCore.Storage.Domain.Entities.Usage;

namespace NovaCore.Storage.API.Endpoints.Usage;

public sealed record CheckQuotaRequest(
    Guid? AppId,
    IReadOnlyList<CheckQuotaFile> Files);

public sealed class CheckQuotaEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Check Quota API",
        "",
        "## User story",
        "As a client, I ask whether a group of files fits the quota before I upload them.",
        "",
        "## Notes",
        "- Requires permission `storage.usage.read`.",
        "- The answer is a prediction and holds no capacity; the upload itself reserves capacity and can still be refused.",
        "- Both the tenant limit and, when `appId` has its own limit, the app limit are checked.",
        "- Up to 1000 files per call.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/storage/quota/check", async (
            [FromBody] CheckQuotaRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new CheckQuotaQuery(request.AppId, request.Files);
            var response = await sender.Send(query, ct);
            return ApiResponse<QuotaEvaluation>.Ok(response);
        })
        .WithTags("Usage")
        .RequirePermissions(StoragePermissions.UsageRead)
        .WithSummary("Storage_CheckQuota")
        .WithDisplayName("Check Quota API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<QuotaEvaluation>>();
    }
}
