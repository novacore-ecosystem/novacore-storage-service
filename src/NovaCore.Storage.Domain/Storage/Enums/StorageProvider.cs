namespace NovaCore.Storage.Domain.Storage.Enums;

/// <summary>
/// Physical object storage platform
/// </summary>
public enum StorageProvider
{
    /// <summary>MinIO</summary>
    MinIo = 1,
    /// <summary>Amazon S3 or compatible</summary>
    S3 = 2,
}

