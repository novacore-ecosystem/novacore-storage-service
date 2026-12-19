namespace NovaCore.Storage.Domain.Resources.Enums;

/// <summary>
/// Who may read a resource without a grant
/// </summary>
public enum ResourceVisibility
{
    /// <summary>Only authorized callers</summary>
    Private = 1,
    /// <summary>Anyone, when explicitly allowed</summary>
    Public = 2,
}

