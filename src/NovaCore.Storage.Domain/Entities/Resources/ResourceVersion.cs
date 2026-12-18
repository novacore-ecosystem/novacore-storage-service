namespace NovaCore.Storage.Domain.Entities.Resources;

/// <summary>
/// One stored content version of a resource
/// </summary>
public sealed class ResourceVersion : BaseEntity<Guid>
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Resource this version belongs to</summary>
    public Guid ResourceId { get; private set; }
    /// <summary>Sequential number, starting at 1</summary>
    public int VersionNo { get; private set; }
    /// <summary>Media type of this version</summary>
    public MimeType MimeType { get; private set; } = null!;
    /// <summary>Size in bytes of the original content</summary>
    public long Size { get; private set; }
    /// <summary>Content checksum, when known</summary>
    public string? Checksum { get; private set; }
    /// <summary>Subject that produced this version</summary>
    public Guid CreatedBy { get; private set; }

    private ResourceVersion()
    {
    }

    /// <summary>
    /// Records a version
    /// </summary>
    /// <param name="resource">Resource the version belongs to</param>
    /// <param name="createdBy">Subject id</param>
    /// <param name="checksum">Content checksum</param>
    /// <returns>The version</returns>
    public static ResourceVersion Create(
        Resource resource,
        Guid createdBy,
        string? checksum)
    {
        Guard.Positive(resource.CurrentVersionNo, "Version number");

        return new ResourceVersion
        {
            Id = Guid.CreateVersion7(),
            TenantId = resource.TenantId,
            ResourceId = resource.Id,
            VersionNo = resource.CurrentVersionNo,
            MimeType = resource.MimeType,
            Size = resource.Size,
            Checksum = checksum,
            CreatedBy = createdBy,
        };
    }
}
