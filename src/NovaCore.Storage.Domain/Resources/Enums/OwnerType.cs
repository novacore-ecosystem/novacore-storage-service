namespace NovaCore.Storage.Domain.Resources.Enums;

/// <summary>
/// Kind of subject that owns a resource
/// </summary>
public enum OwnerType
{
    /// <summary>A user</summary>
    User = 1,
    /// <summary>The tenant itself</summary>
    Tenant = 2,
    /// <summary>A backend service</summary>
    Service = 3,
    /// <summary>A front-end app</summary>
    App = 4,
}

