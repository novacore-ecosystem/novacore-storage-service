namespace NovaCore.Storage.Domain.Usage;

/// <summary>
/// Storage limits of a tenant, or of one app of the tenant
/// </summary>
public sealed class StorageQuotaConfiguration : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>App the limit applies to; null for the whole tenant</summary>
    public Guid? AppId { get; private set; }
    /// <summary>Total bytes allowed</summary>
    public long QuotaBytes { get; private set; }
    /// <summary>Largest single file in bytes</summary>
    public long MaxFileSizeBytes { get; private set; }

    private StorageQuotaConfiguration()
    {
    }

    /// <summary>
    /// Creates a limit
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null for the whole tenant</param>
    /// <param name="quotaBytes">Total bytes allowed</param>
    /// <param name="maxFileSizeBytes">Largest single file in bytes</param>
    /// <returns>The configuration</returns>
    public static StorageQuotaConfiguration Create(
        Guid tenantId,
        Guid? appId,
        long quotaBytes,
        long maxFileSizeBytes)
    {
        Guard.NotEmpty(tenantId, "Tenant id");
        Guard.NotEmptyWhenSet(appId, "App id");
        Guard.Positive(quotaBytes, "Quota");
        Guard.Positive(maxFileSizeBytes, "Max file size");
        if (maxFileSizeBytes > quotaBytes)
            throw ExceptionFactory.InvalidRange("Maximum file size cannot exceed the quota.");

        return new StorageQuotaConfiguration
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            AppId = appId,
            QuotaBytes = quotaBytes,
            MaxFileSizeBytes = maxFileSizeBytes,
        };
    }

    /// <summary>
    /// Changes the limits
    /// </summary>
    /// <param name="quotaBytes">Total bytes allowed</param>
    /// <param name="maxFileSizeBytes">Largest single file in bytes</param>
    public void ChangeLimits(
        long quotaBytes,
        long maxFileSizeBytes)
    {
        Guard.Positive(quotaBytes, "Quota");
        Guard.Positive(maxFileSizeBytes, "Max file size");
        if (maxFileSizeBytes > quotaBytes)
            throw ExceptionFactory.InvalidRange("Maximum file size cannot exceed the quota.");

        QuotaBytes = quotaBytes;
        MaxFileSizeBytes = maxFileSizeBytes;
        Touch();
    }

    /// <summary>
    /// Predicts whether new files fit, without reserving anything
    /// </summary>
    /// <param name="currentUsage">Bytes used now, reservations included</param>
    /// <param name="fileSizes">Sizes of the files to add</param>
    /// <returns>The evaluation</returns>
    public QuotaEvaluation Evaluate(
        long currentUsage,
        IReadOnlyCollection<long> fileSizes)
    {
        Guard.NotNegative(currentUsage, "Current usage");

        var requested = fileSizes.Sum();
        var projected = currentUsage + requested;
        var hasOversizedFile = fileSizes.Any(size => size > MaxFileSizeBytes);
        var fits = projected <= QuotaBytes;
        var percentage = Math.Round(projected * 100d / QuotaBytes, 2);

        return new QuotaEvaluation(
            fits && !hasOversizedFile,
            currentUsage,
            requested,
            projected,
            QuotaBytes,
            Math.Max(0, QuotaBytes - projected),
            percentage);
    }
}
