namespace NovaCore.Storage.Domain.Resources.Enums;

/// <summary>
/// Lifecycle state of a resource
/// </summary>
public enum ResourceStatus
{
    /// <summary>Registered, content not stored yet</summary>
    Pending = 1,
    /// <summary>Content stored and usable</summary>
    Active = 2,
    /// <summary>Removed from use</summary>
    Deleted = 3,
}

