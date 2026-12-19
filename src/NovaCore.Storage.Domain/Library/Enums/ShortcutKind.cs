namespace NovaCore.Storage.Domain.Library.Enums;

/// <summary>
/// Way a user keeps a reference to a resource
/// </summary>
public enum ShortcutKind
{
    /// <summary>Plain reference</summary>
    Shortcut = 1,
    /// <summary>Marked as favorite</summary>
    Favorite = 2,
    /// <summary>Pinned to the top</summary>
    Pinned = 3,
}

