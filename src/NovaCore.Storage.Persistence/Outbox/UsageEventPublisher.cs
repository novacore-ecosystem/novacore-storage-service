using System.Text.Json;

using NovaCore.Storage.Application.Abstractions.Messaging;

namespace NovaCore.Storage.Persistence.Outbox;

/// <summary>
/// Stages usage changes as outbox events inside the current unit of work
/// </summary>
public sealed class UsageEventPublisher(StorageDbContext context)
    : IUsageEventPublisher, IPersistenceService
{
    /// <summary>Event type name of a usage change</summary>
    public const string EventType = "usage.delta.v1";

    public async Task PublishAsync(
        UsageDelta delta,
        CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(delta);
        var outboxEvent = OutboxEvent.Create(EventType, payload);

        await context.OutboxEvents.AddAsync(outboxEvent, ct);
    }
}
