using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Messaging;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Configuration;
using NovaCore.Storage.Application.Features.Resources.Common;
using NovaCore.Storage.Domain.Storage;

namespace NovaCore.Storage.Application.Features.Resources.Commands.UploadResource;

public sealed class UploadResourceHandler(
    ICurrentTenant currentTenant,
    ICurrentUserService currentUser,
    IQuotaService quotaService,
    IResourceWriteService resourceWriteService,
    IObjectStorage objectStorage,
    IImageProcessor imageProcessor,
    IUsageEventPublisher usagePublisher,
    IUnitOfWork unitOfWork,
    IOptions<StorageLimitsOptions> limits) : ICommandHandler<UploadResourceCommand, UploadResourceResult>
{
    public async Task<UploadResourceResult> Handle(
        UploadResourceCommand request,
        CancellationToken ct = default)
    {
        // Caller
        var tenantId = currentTenant.GetRequiredId();
        var ownerId = request.OwnerId ?? currentUser.GetUserId()
            ?? throw new BadRequestException("An owner is required when the caller is not a user.");
        var actorId = currentUser.GetUserId() ?? ownerId;

        // Content rules
        var mimeType = MimeType.Create(request.MimeType);
        var allowedMimeTypes = limits.Value.AllowedMimeTypes;
        var isMimeAllowed = allowedMimeTypes.Length == 0
            || allowedMimeTypes.Contains(mimeType.Value);
        if (!isMimeAllowed)
            throw new BadRequestException($"Media type '{mimeType.Value}' is not allowed.");

        // Capacity
        var reservation = await quotaService.TryReserveAsync(
            tenantId,
            request.AppId,
            actorId,
            [request.Size],
            ct);
        if (reservation.ReservationId is not { } reservationId)
            throw new BadRequestException("The upload exceeds the storage quota or the file size limit.");

        var stored = new List<(string Bucket, string Key)>();
        try
        {
            var resource = Resource.Create(
                tenantId,
                request.AppId,
                ownerId,
                request.OwnerType,
                request.Type,
                ResourceCategory.Create(request.Category),
                FileName.Create(request.FileName),
                mimeType,
                request.Visibility);

            var bucket = ObjectKeyBuilder.BucketName(tenantId);
            await objectStorage.EnsureBucketAsync(bucket, ct);

            // Original
            var canMakeVariants = imageProcessor.CanProcess(mimeType.Value);
            await using var buffered = canMakeVariants
                ? await BufferAsync(request.Content, ct)
                : null;
            var source = buffered ?? request.Content;

            var originalKey = ObjectKeyBuilder.Build(resource, 1, null);
            var info = await objectStorage.PutAsync(
                bucket,
                originalKey,
                source,
                buffered?.Length ?? request.Size,
                mimeType.Value,
                ct);
            stored.Add((bucket, originalKey));

            if (info.Size > request.Size)
                throw new BadRequestException("The content is larger than the declared size.");

            var versionNo = resource.Activate(info.Size);
            var original = StorageObject.Create(
                resource,
                versionNo,
                objectStorage.Provider,
                bucket,
                originalKey,
                null,
                mimeType);
            original.MarkStored(
                info.Size,
                info.Checksum,
                info.ObjectVersion);

            // Variants
            var variantObjects = canMakeVariants
                ? await StoreVariantsAsync(
                    resource,
                    versionNo,
                    bucket,
                    buffered!,
                    stored,
                    ct)
                : [];

            // Persist
            await resourceWriteService.AddAsync(resource, ct);
            await resourceWriteService.AddObjectAsync(original, ct);
            foreach (var variant in variantObjects)
                await resourceWriteService.AddObjectAsync(variant, ct);

            var version = ResourceVersion.Create(
                resource,
                actorId,
                info.Checksum);
            await resourceWriteService.AddVersionAsync(version, ct);

            var delta = new UsageDelta(
                tenantId,
                request.AppId,
                currentUser.GetUserId(),
                request.Type,
                info.Size,
                variantObjects.Sum(v => v.Size),
                1);
            await usagePublisher.PublishAsync(delta, ct);

            await unitOfWork.SaveChangesAsync(ct);
            await quotaService.CommitAsync(
                tenantId,
                reservationId,
                ct);

            return new UploadResourceResult(
                resource.Id,
                resource.FileName.Value,
                resource.MimeType.Value,
                resource.Size,
                resource.Status,
                versionNo);
        }
        catch
        {
            await CleanUpAsync(
                tenantId,
                reservationId,
                stored);
            throw;
        }
    }

    private async Task<List<StorageObject>> StoreVariantsAsync(
        Resource resource,
        int versionNo,
        string bucket,
        Stream source,
        List<(string Bucket, string Key)> stored,
        CancellationToken ct)
    {
        source.Position = 0;
        var specs = ImageVariantPlan.For(resource.Category);
        var variants = await imageProcessor.GenerateVariantsAsync(
            source,
            specs,
            ct);

        var objects = new List<StorageObject>();
        foreach (var variant in variants)
        {
            var key = ObjectKeyBuilder.Build(
                resource,
                versionNo,
                variant.Name);
            using var content = new MemoryStream(variant.Content);
            var info = await objectStorage.PutAsync(
                bucket,
                key,
                content,
                variant.Content.Length,
                variant.ContentType,
                ct);
            stored.Add((bucket, key));

            var item = StorageObject.Create(
                resource,
                versionNo,
                objectStorage.Provider,
                bucket,
                key,
                variant.Name,
                MimeType.Create(variant.ContentType));
            item.MarkStored(
                info.Size,
                info.Checksum,
                info.ObjectVersion);
            objects.Add(item);
        }

        return objects;
    }

    private static async Task<MemoryStream> BufferAsync(
        Stream content,
        CancellationToken ct)
    {
        var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, ct);
        buffer.Position = 0;

        return buffer;
    }

    // Best effort: a failure here must not hide the original error
    private async Task CleanUpAsync(
        Guid tenantId,
        Guid reservationId,
        List<(string Bucket, string Key)> stored)
    {
        foreach (var (bucket, key) in stored)
        {
            try
            {
                await objectStorage.DeleteAsync(bucket, key);
            }
            catch
            {
                // Left for the reconciliation job
            }
        }

        try
        {
            await quotaService.ReleaseAsync(tenantId, reservationId);
        }
        catch
        {
            // The reservation expires on its own
        }
    }
}
