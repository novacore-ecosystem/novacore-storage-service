using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Messaging;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Common.Permissions;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Domain.Storage;

namespace NovaCore.Storage.Application.Features.Resources.Commands.CloneResource;

public sealed class CloneResourceHandler(
    ICurrentTenant currentTenant,
    ICurrentUserService currentUser,
    IResourceWriteService resourceWriteService,
    IQuotaService quotaService,
    IObjectStorage objectStorage,
    IUsageEventPublisher usagePublisher,
    IUnitOfWork unitOfWork) : ICommandHandler<CloneResourceCommand, Guid>
{
    public async Task<Guid> Handle(
        CloneResourceCommand request,
        CancellationToken ct = default)
    {
        // Tenants
        var sourceTenantId = currentTenant.GetRequiredId();
        var targetTenantId = request.TargetTenantId ?? sourceTenantId;
        var isCrossTenant = targetTenantId != sourceTenantId;
        var canCrossTenants = PermissionExpression.IsGranted(
            currentUser.GetPermissions(),
            StoragePermissions.CrossTenant);
        if (isCrossTenant && !canCrossTenants)
            throw new ForbiddenException("Cloning into another tenant needs an explicit grant.");

        // Source
        var source = await resourceWriteService.FindAsync(
            sourceTenantId,
            request.ResourceId,
            ct)
            ?? throw new NotFoundException(nameof(Resource), request.ResourceId);
        var sourceObjects = await resourceWriteService.GetObjectsAsync(
            sourceTenantId,
            source.Id,
            ct);
        var currentObjects = sourceObjects
            .Where(o => o.Status == StorageObjectStatus.Stored
                && o.VersionNo == source.CurrentVersionNo)
            .ToArray();

        // Capacity of the target
        var actorId = currentUser.GetUserId() ?? request.TargetOwnerId;
        var reservation = await quotaService.TryReserveAsync(
            targetTenantId,
            request.TargetAppId,
            actorId,
            [source.Size],
            ct);
        if (reservation.ReservationId is not { } reservationId)
            throw new BadRequestException("The clone exceeds the storage quota of the target.");

        var created = new List<(string Bucket, string Key)>();
        try
        {
            var copy = source.Clone(
                targetTenantId,
                request.TargetAppId,
                request.TargetOwnerId,
                request.TargetOwnerType);
            var versionNo = copy.Activate(source.Size);

            var targetBucket = ObjectKeyBuilder.BucketName(targetTenantId);
            await objectStorage.EnsureBucketAsync(targetBucket, ct);

            // Physical copies
            var copiedObjects = new List<StorageObject>();
            foreach (var item in currentObjects)
            {
                var targetKey = ObjectKeyBuilder.Build(
                    copy,
                    versionNo,
                    item.Variant);
                var info = await objectStorage.CopyAsync(
                    item.BucketName,
                    item.ObjectKey,
                    targetBucket,
                    targetKey,
                    ct);
                created.Add((targetBucket, targetKey));

                var target = StorageObject.Create(
                    copy,
                    versionNo,
                    objectStorage.Provider,
                    targetBucket,
                    targetKey,
                    item.Variant,
                    item.ContentType);
                target.MarkStored(
                    info.Size,
                    info.Checksum,
                    info.ObjectVersion);
                copiedObjects.Add(target);
            }

            // Persist
            await resourceWriteService.AddAsync(copy, ct);
            foreach (var target in copiedObjects)
                await resourceWriteService.AddObjectAsync(target, ct);

            var version = ResourceVersion.Create(
                copy,
                actorId,
                null);
            await resourceWriteService.AddVersionAsync(version, ct);

            var delta = new UsageDelta(
                targetTenantId,
                request.TargetAppId,
                currentUser.GetUserId(),
                copy.Type,
                copiedObjects
                    .Where(o => o.ObjectType == StorageObjectType.Original)
                    .Sum(o => o.Size),
                copiedObjects
                    .Where(o => o.ObjectType == StorageObjectType.Variant)
                    .Sum(o => o.Size),
                1);
            await usagePublisher.PublishAsync(delta, ct);

            await unitOfWork.SaveChangesAsync(ct);
            await quotaService.CommitAsync(
                targetTenantId,
                reservationId,
                ct);

            return copy.Id;
        }
        catch
        {
            await CleanUpAsync(
                targetTenantId,
                reservationId,
                created);
            throw;
        }
    }

    // Best effort: a failure here must not hide the original error
    private async Task CleanUpAsync(
        Guid tenantId,
        Guid reservationId,
        List<(string Bucket, string Key)> created)
    {
        foreach (var (bucket, key) in created)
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
