namespace NovaCore.Storage.Domain.Entities.Folders;

/// <summary>
/// Virtual folder; independent of physical object keys
/// </summary>
public sealed class Folder : AggregateRoot<Guid>, IAuditable, ISoftDeleteEntity
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>App the folder is grouped under; null when not managed by app</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Subject that owns the folder</summary>
    public Guid OwnerId { get; private set; }
    /// <summary>Parent folder; null at the root</summary>
    public Guid? ParentId { get; private set; }
    /// <summary>Display name</summary>
    public FolderName Name { get; private set; } = null!;
    /// <summary>Whether the folder is deleted</summary>
    public bool IsDeleted { get; private set; }
    /// <summary>Deletion time (UTC)</summary>
    public DateTime? DeletedAt { get; private set; }

    private Folder()
    {
    }

    /// <summary>
    /// Creates a folder
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null</param>
    /// <param name="ownerId">Owner id</param>
    /// <param name="parentId">Parent folder id, or null for the root</param>
    /// <param name="name">Folder name</param>
    /// <returns>The folder</returns>
    public static Folder Create(
        Guid tenantId,
        Guid? appId,
        Guid ownerId,
        Guid? parentId,
        FolderName name)
    {
        Guard.NotEmpty(tenantId, "Tenant id");
        Guard.NotEmptyWhenSet(appId, "App id");
        Guard.NotEmpty(ownerId, "Owner id");
        Guard.NotEmptyWhenSet(parentId, "Parent id");

        return new Folder
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            AppId = appId,
            OwnerId = ownerId,
            ParentId = parentId,
            Name = name,
        };
    }

    // ============================================================================
    // Structure
    // Name and place in the tree; only logical mappings change.
    // ============================================================================
    #region Structure

    /// <summary>
    /// Changes the display name
    /// </summary>
    /// <param name="name">New name</param>
    public void Rename(FolderName name)
    {
        EnsureNotDeleted();

        Name = name;
        Touch();
    }

    /// <summary>
    /// Moves the folder under another parent
    /// </summary>
    /// <param name="parentId">New parent id, or null for the root</param>
    /// <remarks>
    /// Cycles through deeper descendants are checked by the caller, which can see the tree
    /// </remarks>
    public void MoveTo(Guid? parentId)
    {
        EnsureNotDeleted();
        Guard.NotEmptyWhenSet(parentId, "Parent id");

        if (parentId == Id)
            throw ExceptionFactory.InvalidState("A folder cannot be its own parent.");

        ParentId = parentId;
        Touch();
    }

    /// <summary>
    /// Groups the folder under another app, or none
    /// </summary>
    /// <param name="appId">App id, or null</param>
    public void AssignApp(Guid? appId)
    {
        EnsureNotDeleted();
        Guard.NotEmptyWhenSet(appId, "App id");

        AppId = appId;
        Touch();
    }

    /// <summary>
    /// Marks the folder as deleted
    /// </summary>
    public void MarkDeleted()
    {
        if (IsDeleted) return;

        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        Touch();
    }

    #endregion

    private void EnsureNotDeleted()
    {
        if (IsDeleted)
            throw ExceptionFactory.InvalidStatus("A deleted folder cannot change.");
    }
}
