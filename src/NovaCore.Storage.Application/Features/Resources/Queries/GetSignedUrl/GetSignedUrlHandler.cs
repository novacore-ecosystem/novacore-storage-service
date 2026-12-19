using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Common;

namespace NovaCore.Storage.Application.Features.Resources.Queries.GetSignedUrl;

public sealed class GetSignedUrlHandler(
    ICurrentTenant currentTenant,
    IResourceReadService resourceReadService,
    IObjectStorage objectStorage,
    TimeProvider timeProvider) : IQueryHandler<GetSignedUrlQuery, SignedUrlResult>
{
    public async Task<SignedUrlResult> Handle(
        GetSignedUrlQuery request,
        CancellationToken ct = default)
    {
        var item = await resourceReadService.FindObjectAsync(
            currentTenant.GetRequiredId(),
            request.ResourceId,
            request.Variant,
            ct)
            ?? throw new NotFoundException(nameof(Resource), request.ResourceId);

        var lifetime = TimeSpan.FromSeconds(request.LifetimeSeconds);
        var url = await objectStorage.CreateSignedUrlAsync(
            item.BucketName,
            item.ObjectKey,
            lifetime,
            ct);

        return new SignedUrlResult(
            url,
            timeProvider.GetUtcNow().UtcDateTime.Add(lifetime));
    }
}
