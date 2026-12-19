using NovaCore.Storage.Application.Abstractions.Persistence.Resources;

namespace NovaCore.Storage.Persistence.Contexts.Resources.Write;

public sealed class ResourceWriteService(StorageDbContext context)
    : IResourceWriteService, IPersistenceService
{
    public async Task AddAsync(
        Resource resource,
        CancellationToken ct = default)
    {
        await context.Resources.AddAsync(resource, ct);
    }

    public async Task AddVersionAsync(
        ResourceVersion version,
        CancellationToken ct = default)
    {
        await context.ResourceVersions.AddAsync(version, ct);
    }

    public async Task AddObjectAsync(
        StorageObject storageObject,
        CancellationToken ct = default)
    {
        await context.StorageObjects.AddAsync(storageObject, ct);
    }

    public async Task<Resource?> FindAsync(
        Guid tenantId,
        Guid resourceId,
        CancellationToken ct = default)
    {
        var resource = await context.Resources.FirstOrDefaultAsync(
            x => x.TenantId == tenantId
                && x.Id == resourceId
                && !x.IsDeleted,
            ct);

        return resource;
    }

    public async Task<IReadOnlyList<StorageObject>> GetObjectsAsync(
        Guid tenantId,
        Guid resourceId,
        CancellationToken ct = default)
    {
        var objects = await context.StorageObjects
            .Where(x => x.TenantId == tenantId && x.ResourceId == resourceId)
            .ToArrayAsync(ct);

        return objects;
    }
}
