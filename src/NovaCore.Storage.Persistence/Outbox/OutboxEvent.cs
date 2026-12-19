using NovaCore.BuildingBlock.Domain.Abstractions;

namespace NovaCore.Storage.Persistence.Outbox;

/// <summary>
/// Event written in the same transaction as the data change it describes
/// </summary>
public sealed class OutboxEvent : BaseEntity<Guid>
{
    /// <summary>Order of writing</summary>
    public long Sequence { get; private set; }
    /// <summary>Event type name</summary>
    public string Type { get; private set; } = null!;
    /// <summary>JSON body</summary>
    public string Payload { get; private set; } = null!;
    /// <summary>Time the event was applied (UTC)</summary>
    public DateTime? ProcessedAt { get; private set; }
    /// <summary>Failed attempts so far</summary>
    public int Attempts { get; private set; }
    /// <summary>Last failure text</summary>
    public string? LastError { get; private set; }

    private OutboxEvent()
    {
    }

    /// <summary>
    /// Creates an event
    /// </summary>
    /// <param name="type">Event type name</param>
    /// <param name="payload">JSON body</param>
    /// <returns>The event</returns>
    public static OutboxEvent Create(
        string type,
        string payload) => new()
    {
        Id = Guid.CreateVersion7(),
        Type = type,
        Payload = payload,
    };

    /// <summary>
    /// Marks the event as applied
    /// </summary>
    public void MarkProcessed()
    {
        ProcessedAt = DateTime.UtcNow;
        LastError = null;
        Touch();
    }

    /// <summary>
    /// Records a failed attempt
    /// </summary>
    /// <param name="error">Failure text</param>
    public void MarkFailed(string error)
    {
        Attempts++;
        LastError = error.Length > 2000 ? error[..2000] : error;
        Touch();
    }
}
