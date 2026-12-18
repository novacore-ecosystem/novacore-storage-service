namespace NovaCore.Storage.Domain.Entities.Library;

/// <summary>
/// Tag attached to a folder
/// </summary>
public sealed class FolderTag : BaseEntity<Guid>
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Folder</summary>
    public Guid FolderId { get; private set; }
    /// <summary>Tag</summary>
    public Guid TagId { get; private set; }

    private FolderTag()
    {
    }

    /// <summary>
    /// Attaches a tag to a folder
    /// </summary>
    /// <param name="tag">Tag</param>
    /// <param name="folder">Folder</param>
    /// <returns>The link</returns>
    public static FolderTag Create(
        Tag tag,
        Folder folder)
    {
        if (tag.TenantId != folder.TenantId)
            throw ExceptionFactory.InvalidState("A tag can only be used inside its own tenant.");

        return new FolderTag
        {
            Id = Guid.CreateVersion7(),
            TenantId = tag.TenantId,
            FolderId = folder.Id,
            TagId = tag.Id,
        };
    }
}
