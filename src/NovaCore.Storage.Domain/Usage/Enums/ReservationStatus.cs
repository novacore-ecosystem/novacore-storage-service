namespace NovaCore.Storage.Domain.Usage.Enums;

/// <summary>
/// State of a quota reservation
/// </summary>
public enum ReservationStatus
{
    /// <summary>Capacity held</summary>
    Reserved = 1,
    /// <summary>Turned into usage</summary>
    Committed = 2,
    /// <summary>Given back</summary>
    Released = 3,
    /// <summary>Dropped after its deadline</summary>
    Expired = 4,
}

