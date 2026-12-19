using NovaCore.Storage.Application.Abstractions.Messaging;

namespace NovaCore.Storage.Application.Abstractions.Usage;

public interface IUsageProjection
{
    /// <summary>
    /// Applies a usage change to the read model; applying the same sequence twice changes nothing
    /// </summary>
    /// <param name="delta">The change</param>
    /// <param name="sequence">Position of the event in write order</param>
    Task ApplyAsync(
        UsageDelta delta,
        long sequence,
        CancellationToken ct = default);
}
