namespace NovaCore.Storage.Application.Abstractions.Messaging;

public interface IUsageEventPublisher
{
    /// <summary>
    /// Stages a usage change in the same transaction as the data change
    /// </summary>
    /// <param name="delta">The change</param>
    Task PublishAsync(
        UsageDelta delta,
        CancellationToken ct = default);
}
