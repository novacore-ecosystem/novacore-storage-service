namespace NovaCore.Storage.Domain.Entities.Library;

/// <summary>
/// Tag attached to a resource
/// </summary>
public sealed class ResourceTag : BaseEntity<Guid>
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Resource</summary>
    public Guid ResourceId { get; private set; }
    /// <summary>Tag</summary>
    public Guid TagId { get; private set; }

    private ResourceTag()
    {
    }

    /// <summary>
    /// Attaches a tag to a resource
    /// </summary>
    /// <param name="tag">Tag</param>
    /// <param name="resource">Resource</param>
    /// <returns>The link</returns>
    public static ResourceTag Create(
        Tag tag,
        Resource resource)
    {
        if (tag.TenantId != resource.TenantId)
            throw ExceptionFactory.InvalidState("A tag can only be used inside its own tenant.");

        return new ResourceTag
        {
            Id = Guid.CreateVersion7(),
            TenantId = tag.TenantId,
            ResourceId = resource.Id,
            TagId = tag.Id,
        };
    }
}
