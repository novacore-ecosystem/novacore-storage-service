namespace NovaCore.Storage.Domain.Entities.Resources;

/// <summary>
/// Logical resource exposed to other services, independent of its physical objects
/// </summary>
public sealed class Resource : AggregateRoot<Guid>, IAuditable, ISoftDeleteEntity
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>App the resource is grouped under; null when not managed by app</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Id of the owner subject</summary>
    public Guid OwnerId { get; private set; }
    /// <summary>Kind of the owner subject</summary>
    public OwnerType OwnerType { get; private set; }
    /// <summary>Broad kind of content</summary>
    public ResourceType Type { get; private set; }
    /// <summary>Subtype used for grouping</summary>
    public ResourceCategory Category { get; private set; } = null!;
    /// <summary>Original file name, metadata only</summary>
    public FileName FileName { get; private set; } = null!;
    /// <summary>Media type of the current content</summary>
    public MimeType MimeType { get; private set; } = null!;
    /// <summary>Size in bytes of the current original content</summary>
    public long Size { get; private set; }
    /// <summary>Lifecycle state</summary>
    public ResourceStatus Status { get; private set; }
    /// <summary>Who may read without a grant</summary>
    public ResourceVisibility Visibility { get; private set; }
    /// <summary>Number of the current content version; 0 until content is stored</summary>
    public int CurrentVersionNo { get; private set; }
    /// <summary>Whether the resource is deleted</summary>
    public bool IsDeleted { get; private set; }
    /// <summary>Deletion time (UTC)</summary>
    public DateTime? DeletedAt { get; private set; }

    private Resource()
    {
    }

    /// <summary>
    /// Registers a resource whose content is not stored yet
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null when not managed by app</param>
    /// <param name="ownerId">Owner id</param>
    /// <param name="ownerType">Owner kind</param>
    /// <param name="type">Resource type</param>
    /// <param name="category">Resource category</param>
    /// <param name="fileName">Original file name</param>
    /// <param name="mimeType">Media type</param>
    /// <param name="visibility">Visibility</param>
    /// <returns>The pending resource</returns>
    public static Resource Create(
        Guid tenantId,
        Guid? appId,
        Guid ownerId,
        OwnerType ownerType,
        ResourceType type,
        ResourceCategory category,
        FileName fileName,
        MimeType mimeType,
        ResourceVisibility visibility)
    {
        Guard.NotEmpty(tenantId, "Tenant id");
        Guard.NotEmptyWhenSet(appId, "App id");
        Guard.NotEmpty(ownerId, "Owner id");

        return new Resource
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            AppId = appId,
            OwnerId = ownerId,
            OwnerType = ownerType,
            Type = type,
            Category = category,
            FileName = fileName,
            MimeType = mimeType,
            Visibility = visibility,
            Status = ResourceStatus.Pending,
        };
    }

    // ============================================================================
    // Content
    // Stored content and its versions; the number only grows.
    // ============================================================================
    #region Content

    /// <summary>
    /// Confirms the first content is stored
    /// </summary>
    /// <param name="size">Size in bytes</param>
    /// <returns>The new version number</returns>
    public int Activate(long size)
    {
        if (Status != ResourceStatus.Pending)
            throw ExceptionFactory.InvalidStatus("Only a pending resource can be activated.");

        Guard.NotNegative(size, "Size");

        Size = size;
        Status = ResourceStatus.Active;
        CurrentVersionNo = 1;
        Touch();

        return CurrentVersionNo;
    }

    /// <summary>
    /// Replaces the content with a new version
    /// </summary>
    /// <param name="size">Size in bytes</param>
    /// <param name="mimeType">Media type of the new content</param>
    /// <returns>The new version number</returns>
    public int ReplaceContent(
        long size,
        MimeType mimeType)
    {
        if (Status != ResourceStatus.Active)
            throw ExceptionFactory.InvalidStatus("Only an active resource can change content.");

        Guard.NotNegative(size, "Size");

        Size = size;
        MimeType = mimeType;
        CurrentVersionNo++;
        Touch();

        return CurrentVersionNo;
    }

    #endregion

    // ============================================================================
    // Descriptors
    // Name, visibility and app grouping; none of them move physical objects.
    // ============================================================================
    #region Descriptors

    /// <summary>
    /// Changes the file name kept as metadata
    /// </summary>
    /// <param name="fileName">New file name</param>
    public void Rename(FileName fileName)
    {
        EnsureNotDeleted();

        FileName = fileName;
        Touch();
    }

    /// <summary>
    /// Changes who may read without a grant
    /// </summary>
    /// <param name="visibility">New visibility</param>
    public void ChangeVisibility(ResourceVisibility visibility)
    {
        EnsureNotDeleted();

        Visibility = visibility;
        Touch();
    }

    /// <summary>
    /// Groups the resource under another app, or none
    /// </summary>
    /// <param name="appId">App id, or null to stop managing by app</param>
    public void AssignApp(Guid? appId)
    {
        EnsureNotDeleted();
        Guard.NotEmptyWhenSet(appId, "App id");

        AppId = appId;
        Touch();
    }

    #endregion

    // ============================================================================
    // Copy and removal
    // Cloning registers a new resource; deleting is soft.
    // ============================================================================
    #region Copy and removal

    /// <summary>
    /// Registers a copy for another owner, tenant or app
    /// </summary>
    /// <param name="tenantId">Target tenant id</param>
    /// <param name="appId">Target app id, or null</param>
    /// <param name="ownerId">Target owner id</param>
    /// <param name="ownerType">Target owner kind</param>
    /// <returns>The pending copy</returns>
    public Resource Clone(
        Guid tenantId,
        Guid? appId,
        Guid ownerId,
        OwnerType ownerType)
    {
        if (Status != ResourceStatus.Active)
            throw ExceptionFactory.InvalidStatus("Only an active resource can be cloned.");

        return Create(
            tenantId,
            appId,
            ownerId,
            ownerType,
            Type,
            Category,
            FileName,
            MimeType,
            Visibility);
    }

    /// <summary>
    /// Marks the resource as deleted
    /// </summary>
    public void MarkDeleted()
    {
        if (IsDeleted) return;

        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        Status = ResourceStatus.Deleted;
        Touch();
    }

    #endregion

    private void EnsureNotDeleted()
    {
        if (IsDeleted)
            throw ExceptionFactory.InvalidStatus("A deleted resource cannot change.");
    }
}
