using NovaCore.Storage.Application.Features.Resources.DTOs;

namespace NovaCore.Storage.Application.Abstractions.Persistence.Resources;

public interface IResourceReadService
{
    /// <summary>
    /// Gets a resource of a tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="resourceId">Resource id</param>
    /// <returns>The resource, or null</returns>
    Task<ResourceDto?> GetAsync(
        Guid tenantId,
        Guid resourceId,
        CancellationToken ct = default);

    /// <summary>
    /// Pages through resources of a tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id; null means every app and unmanaged resources</param>
    /// <param name="ownerId">Owner id, or null</param>
    /// <param name="type">Resource type, or null</param>
    /// <param name="folderId">Folder id, or null</param>
    /// <param name="pageNumber">Page number</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of resources</returns>
    Task<PaginatedResult<ResourceDto>> SearchAsync(
        Guid tenantId,
        Guid? appId,
        Guid? ownerId,
        ResourceType? type,
        Guid? folderId,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Finds where the bytes of a resource are kept
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="resourceId">Resource id</param>
    /// <param name="variant">Variant name, or null for the original</param>
    /// <returns>The reference, or null</returns>
    Task<StorageObjectRef?> FindObjectAsync(
        Guid tenantId,
        Guid resourceId,
        string? variant,
        CancellationToken ct = default);
}
