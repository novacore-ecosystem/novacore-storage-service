namespace NovaCore.Storage.Domain.Entities.Usage;

/// <summary>
/// Capacity held for an upload in progress
/// </summary>
public sealed class UsageReservation : BaseEntity<Guid>
{
    /// <summary>Owning tenant</summary>
    public Guid TenantId { get; private set; }
    /// <summary>App the capacity counts against; null for tenant level only</summary>
    public Guid? AppId { get; private set; }
    /// <summary>User the capacity counts against</summary>
    public Guid UserId { get; private set; }
    /// <summary>Bytes held</summary>
    public long Bytes { get; private set; }
    /// <summary>Number of files covered</summary>
    public int FileCount { get; private set; }
    /// <summary>Lifecycle state</summary>
    public ReservationStatus Status { get; private set; }
    /// <summary>Deadline after which the hold is dropped (UTC)</summary>
    public DateTime ExpiresAt { get; private set; }

    private UsageReservation()
    {
    }

    /// <summary>
    /// Holds capacity until the deadline
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null</param>
    /// <param name="userId">User id</param>
    /// <param name="bytes">Bytes to hold</param>
    /// <param name="fileCount">Number of files</param>
    /// <param name="expiresAt">Deadline (UTC)</param>
    /// <returns>The reservation</returns>
    public static UsageReservation Create(
        Guid tenantId,
        Guid? appId,
        Guid userId,
        long bytes,
        int fileCount,
        DateTime expiresAt)
    {
        Guard.NotEmpty(tenantId, "Tenant id");
        Guard.NotEmptyWhenSet(appId, "App id");
        Guard.NotEmpty(userId, "User id");
        Guard.Positive(bytes, "Bytes");
        Guard.Positive(fileCount, "File count");

        return new UsageReservation
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            AppId = appId,
            UserId = userId,
            Bytes = bytes,
            FileCount = fileCount,
            ExpiresAt = expiresAt,
            Status = ReservationStatus.Reserved,
        };
    }

    // ============================================================================
    // Outcome
    // A hold ends exactly once: committed, released or expired.
    // ============================================================================
    #region Outcome

    /// <summary>
    /// Turns the hold into real usage
    /// </summary>
    /// <param name="now">Current time (UTC)</param>
    public void Commit(DateTime now)
    {
        EnsureReserved();

        if (IsExpired(now))
            throw ExceptionFactory.InvalidStatus("The reservation has expired.");

        Status = ReservationStatus.Committed;
        Touch();
    }

    /// <summary>
    /// Gives the capacity back
    /// </summary>
    public void Release()
    {
        EnsureReserved();

        Status = ReservationStatus.Released;
        Touch();
    }

    /// <summary>
    /// Drops the hold after its deadline
    /// </summary>
    /// <param name="now">Current time (UTC)</param>
    public void Expire(DateTime now)
    {
        EnsureReserved();

        if (!IsExpired(now))
            throw ExceptionFactory.InvalidStatus("The reservation has not reached its deadline.");

        Status = ReservationStatus.Expired;
        Touch();
    }

    /// <summary>
    /// Whether the deadline has passed
    /// </summary>
    /// <param name="now">Current time (UTC)</param>
    /// <returns>True when expired</returns>
    public bool IsExpired(DateTime now) => now >= ExpiresAt;

    #endregion

    private void EnsureReserved()
    {
        if (Status != ReservationStatus.Reserved)
            throw ExceptionFactory.InvalidStatus("The reservation is already closed.");
    }
}
