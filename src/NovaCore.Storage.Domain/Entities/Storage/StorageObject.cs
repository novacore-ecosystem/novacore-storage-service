namespace NovaCore.Storage.Domain.Entities.Storage;

/// <summary>
/// Physical object kept by a provider for a resource
/// </summary>
public sealed class StorageObject : BaseEntity<Guid>
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>Resource this object belongs to</summary>
    public Guid ResourceId { get; private set; }
    /// <summary>Content version this object belongs to</summary>
    public int VersionNo { get; private set; }
    /// <summary>Provider holding the bytes</summary>
    public StorageProvider Provider { get; private set; }
    /// <summary>Bucket in the provider</summary>
    public string BucketName { get; private set; } = null!;
    /// <summary>Key in the bucket, never exposed outside the service</summary>
    public string ObjectKey { get; private set; } = null!;
    /// <summary>Provider version of the object, when versioning is on</summary>
    public string? ObjectVersion { get; private set; }
    /// <summary>Original or generated</summary>
    public StorageObjectType ObjectType { get; private set; }
    /// <summary>Variant name such as thumbnail; null for the original</summary>
    public string? Variant { get; private set; }
    /// <summary>Media type of the bytes</summary>
    public MimeType ContentType { get; private set; } = null!;
    /// <summary>Size in bytes, 0 until stored</summary>
    public long Size { get; private set; }
    /// <summary>Content checksum, when known</summary>
    public string? Checksum { get; private set; }
    /// <summary>Provider state</summary>
    public StorageObjectStatus Status { get; private set; }

    private StorageObject()
    {
    }

    /// <summary>
    /// Registers an object that is not confirmed in the provider yet
    /// </summary>
    /// <param name="resource">Owning resource</param>
    /// <param name="versionNo">Content version number</param>
    /// <param name="provider">Provider</param>
    /// <param name="bucketName">Bucket name</param>
    /// <param name="objectKey">Object key</param>
    /// <param name="variant">Variant name, or null for the original</param>
    /// <param name="contentType">Media type</param>
    /// <returns>The pending object</returns>
    public static StorageObject Create(
        Resource resource,
        int versionNo,
        StorageProvider provider,
        string bucketName,
        string objectKey,
        string? variant,
        MimeType contentType)
    {
        Guard.Positive(versionNo, "Version number");
        Guard.NotEmpty(bucketName, "Bucket name");
        Guard.NotEmpty(objectKey, "Object key");

        return new StorageObject
        {
            Id = Guid.CreateVersion7(),
            TenantId = resource.TenantId,
            ResourceId = resource.Id,
            VersionNo = versionNo,
            Provider = provider,
            BucketName = bucketName,
            ObjectKey = objectKey,
            ObjectType = variant is null
                ? StorageObjectType.Original
                : StorageObjectType.Variant,
            Variant = variant,
            ContentType = contentType,
            Status = StorageObjectStatus.Pending,
        };
    }

    // ============================================================================
    // State
    // Confirmed by the provider, found missing by reconciliation, or removed.
    // ============================================================================
    #region State

    /// <summary>
    /// Confirms the bytes are in the provider
    /// </summary>
    /// <param name="size">Size in bytes</param>
    /// <param name="checksum">Content checksum</param>
    /// <param name="objectVersion">Provider object version</param>
    public void MarkStored(
        long size,
        string? checksum,
        string? objectVersion)
    {
        if (Status == StorageObjectStatus.Deleted)
            throw ExceptionFactory.InvalidStatus("A deleted object cannot be stored again.");

        Guard.NotNegative(size, "Size");

        Size = size;
        Checksum = checksum;
        ObjectVersion = objectVersion;
        Status = StorageObjectStatus.Stored;
        Touch();
    }

    /// <summary>
    /// Records that the provider no longer has the bytes
    /// </summary>
    public void MarkMissing()
    {
        if (Status != StorageObjectStatus.Stored)
            throw ExceptionFactory.InvalidStatus("Only a stored object can go missing.");

        Status = StorageObjectStatus.Missing;
        Touch();
    }

    /// <summary>
    /// Records that the bytes were removed from the provider
    /// </summary>
    public void MarkDeleted()
    {
        Status = StorageObjectStatus.Deleted;
        Touch();
    }

    #endregion
}
