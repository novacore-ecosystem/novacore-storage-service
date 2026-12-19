namespace NovaCore.Storage.Application.Abstractions.Storage;

/// <summary>Result of storing an object</summary>
/// <param name="Size">Bytes stored</param>
/// <param name="Checksum">Provider checksum</param>
/// <param name="ObjectVersion">Provider object version, when versioning is on</param>
public sealed record StoredObjectInfo(
    long Size,
    string? Checksum,
    string? ObjectVersion);

/// <summary>Inclusive byte range of an HTTP Range request</summary>
/// <param name="From">First byte</param>
/// <param name="To">Last byte, or null for the end</param>
public sealed record ByteRange(
    long From,
    long? To);

/// <summary>Opened object content</summary>
/// <param name="Stream">Content stream</param>
/// <param name="Length">Bytes in the stream</param>
/// <param name="TotalLength">Bytes of the whole object</param>
/// <param name="ContentType">Media type</param>
public sealed record ObjectContent(
    Stream Stream,
    long Length,
    long TotalLength,
    string ContentType);

/// <summary>Size of a generated image rendition</summary>
/// <param name="Name">Variant name</param>
/// <param name="MaxWidth">Widest side in pixels</param>
/// <param name="MaxHeight">Tallest side in pixels</param>
public sealed record ImageVariantSpec(
    string Name,
    int MaxWidth,
    int MaxHeight);

/// <summary>Generated image rendition</summary>
/// <param name="Name">Variant name</param>
/// <param name="Content">Encoded bytes</param>
/// <param name="ContentType">Media type</param>
public sealed record ImageVariant(
    string Name,
    byte[] Content,
    string ContentType);
