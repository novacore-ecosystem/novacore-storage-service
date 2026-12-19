namespace NovaCore.Storage.Domain.Storage.Enums;

/// <summary>
/// State of a physical object
/// </summary>
public enum StorageObjectStatus
{
    /// <summary>Reserved, bytes not confirmed</summary>
    Pending = 1,
    /// <summary>Present in the provider</summary>
    Stored = 2,
    /// <summary>Expected but not found</summary>
    Missing = 3,
    /// <summary>Removed from the provider</summary>
    Deleted = 4,
}

