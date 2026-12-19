namespace NovaCore.Storage.Application.Configuration;

/// <summary>
/// Limits used when a tenant has no quota configuration of its own
/// </summary>
public sealed class StorageLimitsOptions
{
    /// <summary>Section name in configuration</summary>
    public const string SectionName = "StorageLimits";

    /// <summary>Total bytes allowed per tenant</summary>
    public long DefaultQuotaBytes { get; set; } = 5L * 1024 * 1024 * 1024;
    /// <summary>Largest single file in bytes</summary>
    public long DefaultMaxFileSizeBytes { get; set; } = 100L * 1024 * 1024;
    /// <summary>Capacity of the storage backend in bytes; 0 when unknown</summary>
    public long PlatformCapacityBytes { get; set; }
    /// <summary>Minutes an unused reservation is held</summary>
    public int ReservationMinutes { get; set; } = 15;
    /// <summary>Media types accepted for upload; empty accepts all</summary>
    public string[] AllowedMimeTypes { get; set; } = [];
}
