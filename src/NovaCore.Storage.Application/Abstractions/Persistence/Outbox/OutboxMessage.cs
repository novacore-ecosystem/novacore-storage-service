namespace NovaCore.Storage.Application.Abstractions.Persistence.Outbox;

/// <summary>Event waiting to be applied to a read model</summary>
/// <param name="Id">Event id</param>
/// <param name="Sequence">Position in the order events were written</param>
/// <param name="Type">Event type name</param>
/// <param name="Payload">JSON body</param>
/// <param name="Attempts">Failed attempts so far</param>
public sealed record OutboxMessage(
    Guid Id,
    long Sequence,
    string Type,
    string Payload,
    int Attempts);
