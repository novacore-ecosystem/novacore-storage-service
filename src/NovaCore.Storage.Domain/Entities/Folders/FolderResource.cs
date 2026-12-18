namespace NovaCore.Storage.Domain.Entities.Folders;

/// <summary>
/// Association of a resource with a folder; the resource may sit in many folders
/// </summary>
public sealed class FolderResource : BaseEntity<Guid>
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Folder</summary>
    public Guid FolderId { get; private set; }
    /// <summary>Resource</summary>
    public Guid ResourceId { get; private set; }
    /// <summary>Subject that added the association</summary>
    public Guid AddedBy { get; private set; }

    private FolderResource()
    {
    }

    /// <summary>
    /// Places a resource in a folder
    /// </summary>
    /// <param name="folder">Folder</param>
    /// <param name="resource">Resource</param>
    /// <param name="addedBy">Subject id</param>
    /// <returns>The association</returns>
    public static FolderResource Create(
        Folder folder,
        Resource resource,
        Guid addedBy)
    {
        if (folder.TenantId != resource.TenantId)
            throw ExceptionFactory.InvalidState("A folder can only hold resources of its own tenant.");

        if (folder.IsDeleted || resource.IsDeleted)
            throw ExceptionFactory.InvalidStatus("A deleted folder or resource cannot be associated.");

        Guard.NotEmpty(addedBy, "Added by");

        return new FolderResource
        {
            Id = Guid.CreateVersion7(),
            TenantId = folder.TenantId,
            FolderId = folder.Id,
            ResourceId = resource.Id,
            AddedBy = addedBy,
        };
    }
}
