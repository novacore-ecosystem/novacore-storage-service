namespace NovaCore.Storage.Domain.Storage.Enums;

/// <summary>
/// Role of a physical object within a resource
/// </summary>
public enum StorageObjectType
{
    /// <summary>Uploaded content</summary>
    Original = 1,
    /// <summary>Generated rendition such as a thumbnail</summary>
    Variant = 2,
}

