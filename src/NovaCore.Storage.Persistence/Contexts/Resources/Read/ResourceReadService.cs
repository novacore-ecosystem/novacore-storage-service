using NovaCore.BuildingBlock.Application.Abstractions.Common;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Features.Resources.DTOs;
using NovaCore.Storage.Domain.Resources.Enums;
using NovaCore.Storage.Domain.Storage.Enums;

namespace NovaCore.Storage.Persistence.Contexts.Resources.Read;

public sealed class ResourceReadService(StorageDbContext context)
    : IResourceReadService, IPersistenceService
{
    public async Task<ResourceDto?> GetAsync(
        Guid tenantId,
        Guid resourceId,
        CancellationToken ct = default)
    {
        var resource = await context.Resources
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                    && x.Id == resourceId
                    && !x.IsDeleted,
                ct);

        return resource is null ? null : ToDto(resource);
    }

    public async Task<PaginatedResult<ResourceDto>> SearchAsync(
        Guid tenantId,
        Guid? appId,
        Guid? ownerId,
        ResourceType? type,
        Guid? folderId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = context.Resources
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && !x.IsDeleted);

        if (appId is not null) query = query.Where(x => x.AppId == appId);
        if (ownerId is not null) query = query.Where(x => x.OwnerId == ownerId);
        if (type is not null) query = query.Where(x => x.Type == type);
        if (folderId is not null)
            query = query.Where(x => context.FolderResources.Any(f => f.FolderId == folderId && f.ResourceId == x.Id));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToArrayAsync(ct);

        return PaginatedResult<ResourceDto>.Create(
            items.Select(ToDto).ToArray(),
            pageNumber,
            pageSize,
            total);
    }

    public async Task<StorageObjectRef?> FindObjectAsync(
        Guid tenantId,
        Guid resourceId,
        string? variant,
        CancellationToken ct = default)
    {
        var resource = await context.Resources
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId
                    && x.Id == resourceId
                    && !x.IsDeleted
                    && x.Status == ResourceStatus.Active,
                ct);
        if (resource is null) return null;

        var item = await context.StorageObjects
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ResourceId == resourceId
                    && x.VersionNo == resource.CurrentVersionNo
                    && x.Variant == variant
                    && x.Status == StorageObjectStatus.Stored,
                ct);
        if (item is null) return null;

        return new StorageObjectRef(
            resource.Id,
            resource.TenantId,
            item.BucketName,
            item.ObjectKey,
            item.ContentType.Value,
            item.Size,
            resource.FileName.Value,
            resource.Visibility);
    }

    private static ResourceDto ToDto(Resource resource) => new(
        resource.Id,
        resource.AppId,
        resource.OwnerId,
        resource.OwnerType,
        resource.Type,
        resource.Category.Value,
        resource.FileName.Value,
        resource.MimeType.Value,
        resource.Size,
        resource.Status,
        resource.Visibility,
        resource.CurrentVersionNo,
        resource.CreatedAt,
        resource.UpdatedAt);
}
