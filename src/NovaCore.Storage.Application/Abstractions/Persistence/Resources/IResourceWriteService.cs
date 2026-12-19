namespace NovaCore.Storage.Application.Abstractions.Persistence.Resources;

public interface IResourceWriteService
{
    /// <summary>
    /// Stages a new resource
    /// </summary>
    /// <param name="resource">Resource entity</param>
    Task AddAsync(
        Resource resource,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a content version
    /// </summary>
    /// <param name="version">Version entity</param>
    Task AddVersionAsync(
        ResourceVersion version,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a physical object
    /// </summary>
    /// <param name="storageObject">Object entity</param>
    Task AddObjectAsync(
        StorageObject storageObject,
        CancellationToken ct = default);

    /// <summary>
    /// Loads a resource for change
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="resourceId">Resource id</param>
    /// <returns>The resource, or null</returns>
    Task<Resource?> FindAsync(
        Guid tenantId,
        Guid resourceId,
        CancellationToken ct = default);

    /// <summary>
    /// Loads every physical object of a resource for change
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="resourceId">Resource id</param>
    /// <returns>The objects of all versions</returns>
    Task<IReadOnlyList<StorageObject>> GetObjectsAsync(
        Guid tenantId,
        Guid resourceId,
        CancellationToken ct = default);
}
