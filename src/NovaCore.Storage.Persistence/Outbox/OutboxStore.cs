using NovaCore.Storage.Application.Abstractions.Persistence.Outbox;

namespace NovaCore.Storage.Persistence.Outbox;

public sealed class OutboxStore(StorageDbContext context)
    : IOutboxStore, IPersistenceService
{
    public async Task<IReadOnlyList<OutboxMessage>> FetchPendingAsync(
        int take,
        int maxAttempts,
        CancellationToken ct = default)
    {
        var events = await context.OutboxEvents
            .AsNoTracking()
            .Where(x => x.ProcessedAt == null && x.Attempts < maxAttempts)
            .OrderBy(x => x.Sequence)
            .Take(take)
            .ToArrayAsync(ct);

        return events
            .Select(x => new OutboxMessage(
                x.Id,
                x.Sequence,
                x.Type,
                x.Payload,
                x.Attempts))
            .ToArray();
    }

    public async Task MarkProcessedAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var outboxEvent = await context.OutboxEvents.FirstAsync(x => x.Id == id, ct);

        outboxEvent.MarkProcessed();
        await context.SaveChangesAsync(ct);
    }

    public async Task MarkFailedAsync(
        Guid id,
        string error,
        CancellationToken ct = default)
    {
        var outboxEvent = await context.OutboxEvents.FirstAsync(x => x.Id == id, ct);

        outboxEvent.MarkFailed(error);
        await context.SaveChangesAsync(ct);
    }
}
