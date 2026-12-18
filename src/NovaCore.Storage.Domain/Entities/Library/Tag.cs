namespace NovaCore.Storage.Domain.Entities.Library;

/// <summary>
/// Generic organizational label of a tenant, optionally scoped to an app
/// </summary>
public sealed class Tag : BaseEntity<Guid>
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>App the tag is scoped to; null when shared across the tenant</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Normalized name</summary>
    public TagName Name { get; private set; } = null!;

    private Tag()
    {
    }

    /// <summary>
    /// Creates a tag
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null</param>
    /// <param name="name">Tag name</param>
    /// <returns>The tag</returns>
    public static Tag Create(
        Guid tenantId,
        Guid? appId,
        TagName name)
    {
        Guard.NotEmpty(tenantId, "Tenant id");
        Guard.NotEmptyWhenSet(appId, "App id");

        return new Tag
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            AppId = appId,
            Name = name,
        };
    }

    /// <summary>
    /// Changes the name
    /// </summary>
    /// <param name="name">New name</param>
    public void Rename(TagName name)
    {
        Name = name;
        Touch();
    }
}
