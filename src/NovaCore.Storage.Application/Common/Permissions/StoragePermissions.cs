namespace NovaCore.Storage.Application.Common.Permissions;

/// <summary>
/// Permission keys owned by the storage service
/// </summary>
public static class StoragePermissions
{
    /// <summary>Read resources and their metadata</summary>
    public const string ResourcesRead = "storage.resources.read";
    /// <summary>Upload, replace, rename and clone resources</summary>
    public const string ResourcesWrite = "storage.resources.write";
    /// <summary>Delete resources</summary>
    public const string ResourcesDelete = "storage.resources.delete";
    /// <summary>Manage folders, tags and shortcuts</summary>
    public const string LibraryManage = "storage.library.manage";
    /// <summary>Read usage and quota</summary>
    public const string UsageRead = "storage.usage.read";
    /// <summary>Change quota configuration</summary>
    public const string QuotaManage = "storage.quota.manage";
    /// <summary>Read resource content on behalf of a backend service</summary>
    public const string InternalRead = "storage.internal.read";
    /// <summary>Act on resources of other tenants where explicitly allowed</summary>
    public const string CrossTenant = "storage.cross-tenant";
}
