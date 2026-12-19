namespace NovaCore.Storage.Application.Abstractions.Security;

public interface ICallerContext
{
    /// <summary>Tenant taken from the verified token, never from the request</summary>
    Guid TenantId { get; }
    /// <summary>User id, or null for a service caller</summary>
    Guid? UserId { get; }
    /// <summary>Whether the caller is another backend service</summary>
    bool IsService { get; }
    /// <summary>Name of the calling service, when it is one</summary>
    string? ServiceName { get; }

    /// <summary>
    /// Whether the caller holds a permission
    /// </summary>
    /// <param name="permission">Permission key</param>
    /// <returns>True when granted</returns>
    bool HasPermission(string permission);
}
