using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Common;

namespace NovaCore.Storage.Application.Features.Resources.Queries.OpenResourceContent;

public sealed class OpenResourceContentHandler(
    ICurrentTenant currentTenant,
    IResourceReadService resourceReadService,
    IObjectStorage objectStorage) : IQueryHandler<OpenResourceContentQuery, OpenResourceContentResult>
{
    public async Task<OpenResourceContentResult> Handle(
        OpenResourceContentQuery request,
        CancellationToken ct = default)
    {
        var item = await resourceReadService.FindObjectAsync(
            currentTenant.GetRequiredId(),
            request.ResourceId,
            request.Variant,
            ct)
            ?? throw new NotFoundException(nameof(Resource), request.ResourceId);

        var content = await objectStorage.OpenReadAsync(
            item.BucketName,
            item.ObjectKey,
            request.Range,
            ct)
            ?? throw new NotFoundException(nameof(StorageObject), request.ResourceId);

        return new OpenResourceContentResult(
            content,
            item.FileName,
            item.Visibility);
    }
}
