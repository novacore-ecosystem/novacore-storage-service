using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Security;
using NovaCore.Storage.Application.Abstractions.Storage;

namespace NovaCore.Storage.Application.Features.Resources.Queries.GetSignedUrl;

public sealed class GetSignedUrlHandler(
    ICallerContext caller,
    IResourceReadService resourceReadService,
    IObjectStorage objectStorage,
    TimeProvider timeProvider) : IQueryHandler<GetSignedUrlQuery, SignedUrlResult>
{
    public async Task<SignedUrlResult> Handle(
        GetSignedUrlQuery request,
        CancellationToken ct = default)
    {
        var item = await resourceReadService.FindObjectAsync(
            caller.TenantId,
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
