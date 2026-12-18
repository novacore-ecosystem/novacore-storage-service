namespace NovaCore.Storage.Domain.Entities.Library;

/// <summary>
/// Personal reference to a resource: shortcut, favorite or pinned; never a copy
/// </summary>
public sealed class ResourceShortcut : BaseEntity<Guid>
{
    /// <summary>Owning tenant of the user</summary>
    public Guid TenantId { get; private set; }
    /// <summary>User that keeps the reference</summary>
    public Guid UserId { get; private set; }
    /// <summary>Referenced resource</summary>
    public Guid ResourceId { get; private set; }
    /// <summary>Way the reference is kept</summary>
    public ShortcutKind Kind { get; private set; }
    /// <summary>Folder the shortcut is shown in; null at the top level</summary>
    public Guid? FolderId { get; private set; }

    private ResourceShortcut()
    {
    }

    /// <summary>
    /// Creates a reference to a resource
    /// </summary>
    /// <param name="userId">User id</param>
    /// <param name="resource">Referenced resource</param>
    /// <param name="kind">Kind of reference</param>
    /// <param name="folderId">Folder id, or null</param>
    /// <returns>The reference</returns>
    public static ResourceShortcut Create(
        Guid userId,
        Resource resource,
        ShortcutKind kind,
        Guid? folderId)
    {
        Guard.NotEmpty(userId, "User id");
        Guard.NotEmptyWhenSet(folderId, "Folder id");

        if (resource.IsDeleted)
            throw ExceptionFactory.InvalidStatus("A deleted resource cannot be referenced.");

        return new ResourceShortcut
        {
            Id = Guid.CreateVersion7(),
            TenantId = resource.TenantId,
            UserId = userId,
            ResourceId = resource.Id,
            Kind = kind,
            FolderId = folderId,
        };
    }

    /// <summary>
    /// Changes the way the reference is kept
    /// </summary>
    /// <param name="kind">New kind</param>
    public void ChangeKind(ShortcutKind kind)
    {
        Kind = kind;
        Touch();
    }
}
