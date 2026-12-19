namespace NovaCore.Storage.Application.Abstractions.Storage;

public interface IObjectStorage
{
    /// <summary>Platform behind this implementation</summary>
    StorageProvider Provider { get; }

    /// <summary>
    /// Creates the bucket when it does not exist
    /// </summary>
    /// <param name="bucket">Bucket name</param>
    Task EnsureBucketAsync(
        string bucket,
        CancellationToken ct = default);

    /// <summary>
    /// Stores content
    /// </summary>
    /// <param name="bucket">Bucket name</param>
    /// <param name="key">Object key</param>
    /// <param name="content">Content stream</param>
    /// <param name="size">Bytes to read from the stream</param>
    /// <param name="contentType">Media type</param>
    /// <returns>What the provider stored</returns>
    Task<StoredObjectInfo> PutAsync(
        string bucket,
        string key,
        Stream content,
        long size,
        string contentType,
        CancellationToken ct = default);

    /// <summary>
    /// Opens content for streaming
    /// </summary>
    /// <param name="bucket">Bucket name</param>
    /// <param name="key">Object key</param>
    /// <param name="range">Byte range, or null for everything</param>
    /// <returns>The content, or null when missing</returns>
    Task<ObjectContent?> OpenReadAsync(
        string bucket,
        string key,
        ByteRange? range,
        CancellationToken ct = default);

    /// <summary>
    /// Reads size and checksum without the bytes
    /// </summary>
    /// <param name="bucket">Bucket name</param>
    /// <param name="key">Object key</param>
    /// <returns>The info, or null when missing</returns>
    Task<StoredObjectInfo?> HeadAsync(
        string bucket,
        string key,
        CancellationToken ct = default);

    /// <summary>
    /// Copies an object inside the provider
    /// </summary>
    /// <param name="sourceBucket">Source bucket</param>
    /// <param name="sourceKey">Source key</param>
    /// <param name="targetBucket">Target bucket</param>
    /// <param name="targetKey">Target key</param>
    /// <returns>What the provider stored</returns>
    Task<StoredObjectInfo> CopyAsync(
        string sourceBucket,
        string sourceKey,
        string targetBucket,
        string targetKey,
        CancellationToken ct = default);

    /// <summary>
    /// Deletes an object; a missing object is not an error
    /// </summary>
    /// <param name="bucket">Bucket name</param>
    /// <param name="key">Object key</param>
    Task DeleteAsync(
        string bucket,
        string key,
        CancellationToken ct = default);

    /// <summary>
    /// Makes a temporary download address
    /// </summary>
    /// <param name="bucket">Bucket name</param>
    /// <param name="key">Object key</param>
    /// <param name="lifetime">How long the address works</param>
    /// <returns>The signed address</returns>
    Task<string> CreateSignedUrlAsync(
        string bucket,
        string key,
        TimeSpan lifetime,
        CancellationToken ct = default);
}
