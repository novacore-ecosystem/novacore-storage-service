using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Security;
using NovaCore.Storage.Application.Abstractions.Storage;

namespace NovaCore.Storage.Application.Features.Resources.Queries.OpenResourceContent;

public sealed class OpenResourceContentHandler(
    ICallerContext caller,
    IResourceReadService resourceReadService,
    IObjectStorage objectStorage) : IQueryHandler<OpenResourceContentQuery, OpenResourceContentResult>
{
    public async Task<OpenResourceContentResult> Handle(
        OpenResourceContentQuery request,
        CancellationToken ct = default)
    {
        var item = await resourceReadService.FindObjectAsync(
            caller.TenantId,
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
