namespace NovaCore.Storage.Application.Abstractions.Persistence.Outbox;

public interface IOutboxStore
{
    /// <summary>
    /// Reads unprocessed events in write order, skipping those that failed too often
    /// </summary>
    /// <param name="take">Most events to return</param>
    /// <param name="maxAttempts">Failed attempts after which an event is parked</param>
    /// <returns>The events</returns>
    Task<IReadOnlyList<OutboxMessage>> FetchPendingAsync(
        int take,
        int maxAttempts,
        CancellationToken ct = default);

    /// <summary>
    /// Marks an event as applied
    /// </summary>
    /// <param name="id">Event id</param>
    Task MarkProcessedAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Records a failed attempt
    /// </summary>
    /// <param name="id">Event id</param>
    /// <param name="error">Failure text</param>
    Task MarkFailedAsync(
        Guid id,
        string error,
        CancellationToken ct = default);
}
