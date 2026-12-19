namespace NovaCore.Storage.Infrastructure.Tenancy;

public sealed class TenancySettings
{
    public const string Section = "MultiTenancy";

    /// <summary>Reads tenants from the tenant service instead of the static list</summary>
    public bool Enabled { get; set; }
    /// <summary>Address of the tenant service</summary>
    public string TenantServiceAddress { get; set; } = string.Empty;
    /// <summary>Key identifying this service to the tenant service</summary>
    public string ServiceKey { get; set; } = string.Empty;
}
