namespace NovaCore.Storage.Domain.Storage;

/// <summary>
/// Builds bucket names and object keys; the original file name never takes part
/// </summary>
public static class ObjectKeyBuilder
{
    /// <summary>Variant name of the original content</summary>
    public const string OriginalName = "original";

    /// <summary>
    /// Bucket name of a tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>The bucket name</returns>
    public static string BucketName(Guid tenantId) => $"nova-{tenantId:N}";

    /// <summary>
    /// Key of one object of a resource
    /// </summary>
    /// <param name="resource">Owning resource</param>
    /// <param name="versionNo">Content version number</param>
    /// <param name="variant">Variant name, or null for the original</param>
    /// <returns>The object key</returns>
    public static string Build(
        Resource resource,
        int versionNo,
        string? variant)
    {
        Guard.Positive(versionNo, "Version number");

        var stem = variant ?? OriginalName;
        var versionSuffix = versionNo > 1 ? $"-v{versionNo}" : string.Empty;
        var fileName = $"{stem}{versionSuffix}{Extension(resource.FileName, variant)}";

        var isAvatar = resource.OwnerType == OwnerType.User
            && resource.Type == ResourceType.Image
            && resource.Category.Value == "avatars";
        if (isAvatar)
            return $"users/{resource.OwnerId}/avatars/{fileName}";

        var createdAt = resource.CreatedAt;

        return $"resources/{createdAt:yyyy}/{createdAt:MM}/{TypeFolder(resource.Type)}/{resource.Category.Value}/{resource.Id}/{fileName}";
    }

    /// <summary>
    /// Folder name of a resource type
    /// </summary>
    /// <param name="type">Resource type</param>
    /// <returns>The folder name</returns>
    public static string TypeFolder(ResourceType type) => type switch
    {
        ResourceType.Document => "documents",
        ResourceType.Image => "images",
        ResourceType.Video => "videos",
        ResourceType.Audio => "audio",
        ResourceType.Archive => "archives",
        ResourceType.Export => "exports",
        _ => "others",
    };

    /// <summary>
    /// Safe extension taken from the file name; generated variants are always webp
    /// </summary>
    /// <param name="fileName">Original file name</param>
    /// <param name="variant">Variant name, or null for the original</param>
    /// <returns>The extension with its dot</returns>
    private static string Extension(
        FileName fileName,
        string? variant)
    {
        if (variant is not null) return ".webp";

        var raw = Path.GetExtension(fileName.Value).TrimStart('.').ToLowerInvariant();
        var isSafe = raw.Length is > 0 and <= 10 && raw.All(char.IsAsciiLetterOrDigit);

        return isSafe ? $".{raw}" : ".bin";
    }
}
