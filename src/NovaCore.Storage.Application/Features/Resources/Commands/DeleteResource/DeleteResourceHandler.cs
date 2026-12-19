using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Messaging;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Common;

namespace NovaCore.Storage.Application.Features.Resources.Commands.DeleteResource;

public sealed class DeleteResourceHandler(
    ICurrentTenant currentTenant,
    ICurrentUserService currentUser,
    IResourceWriteService resourceWriteService,
    IObjectStorage objectStorage,
    IUsageEventPublisher usagePublisher,
    IUnitOfWork unitOfWork,
    ILogger<DeleteResourceHandler> logger) : ICommandHandler<DeleteResourceCommand>
{
    public async Task Handle(
        DeleteResourceCommand request,
        CancellationToken ct = default)
    {
        var tenantId = currentTenant.GetRequiredId();
        var resource = await resourceWriteService.FindAsync(
            tenantId,
            request.ResourceId,
            ct)
            ?? throw new NotFoundException(nameof(Resource), request.ResourceId);
        var objects = await resourceWriteService.GetObjectsAsync(
            tenantId,
            resource.Id,
            ct);

        // Logical removal first; the provider is cleaned afterwards
        var keys = objects
            .Where(o => o.Status != StorageObjectStatus.Deleted)
            .Select(o => (o.BucketName, o.ObjectKey))
            .ToArray();
        var originalBytes = objects
            .Where(o => o.Status == StorageObjectStatus.Stored && o.ObjectType == StorageObjectType.Original)
            .Sum(o => o.Size);
        var variantBytes = objects
            .Where(o => o.Status == StorageObjectStatus.Stored && o.ObjectType == StorageObjectType.Variant)
            .Sum(o => o.Size);

        resource.MarkDeleted();
        foreach (var item in objects)
            item.MarkDeleted();

        var delta = new UsageDelta(
            tenantId,
            resource.AppId,
            currentUser.GetUserId(),
            resource.Type,
            -originalBytes,
            -variantBytes,
            -1);
        await usagePublisher.PublishAsync(delta, ct);

        await unitOfWork.SaveChangesAsync(ct);

        // Provider cleanup; the data is already gone, so a failure here only leaves an orphan for reconciliation
        foreach (var (bucket, key) in keys)
        {
            try
            {
                await objectStorage.DeleteAsync(bucket, key, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Provider object {Bucket}/{Key} was not deleted", bucket, key);
            }
        }
    }
}
