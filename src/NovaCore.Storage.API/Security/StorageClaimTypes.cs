namespace NovaCore.Storage.API.Security;

/// <summary>
/// Claim types read by this service besides the shared ones
/// </summary>
public static class StorageClaimTypes
{
    /// <summary>Name of the calling backend service; present only on service tokens</summary>
    public const string ServiceName = "service_name";
}
