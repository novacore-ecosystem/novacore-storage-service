using System.Text.Json;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using NovaCore.Storage.Application.Abstractions.Messaging;
using NovaCore.Storage.Application.Abstractions.Persistence.Outbox;
using NovaCore.Storage.Application.Abstractions.Usage;
using NovaCore.Storage.Infrastructure.ReadModels;

namespace NovaCore.Storage.Infrastructure.BackgroundJobs;

/// <summary>
/// Applies outbox events to the usage read model in write order
/// </summary>
/// <remarks>
/// A failing event stops the batch so later events never overtake it; after enough failures it is parked
/// </remarks>
public sealed class UsageOutboxWorker(
    IServiceScopeFactory scopeFactory,
    IUsageProjection projection,
    IOptions<MongoUsageOptions> options,
    ILogger<UsageOutboxWorker> logger) : BackgroundService
{
    /// <summary>Event type name of a usage change</summary>
    public const string UsageEventType = "usage.delta.v1";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        var delay = TimeSpan.FromSeconds(settings.PollSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var applied = await ProcessBatchAsync(stoppingToken);
                if (applied == 0)
                    await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Usage outbox batch failed");
                await Task.Delay(delay, stoppingToken);
            }
        }
    }

    /// <summary>
    /// Applies one batch of pending events
    /// </summary>
    /// <returns>Number of events applied</returns>
    public async Task<int> ProcessBatchAsync(CancellationToken ct)
    {
        var settings = options.Value;
        await using var scope = scopeFactory.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IOutboxStore>();

        var messages = await store.FetchPendingAsync(
            settings.BatchSize,
            settings.MaxAttempts,
            ct);

        var applied = 0;
        foreach (var message in messages)
        {
            try
            {
                await ApplyAsync(message, ct);
                await store.MarkProcessedAsync(message.Id, ct);
                applied++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Outbox event {EventId} failed (attempt {Attempt})",
                    message.Id,
                    message.Attempts + 1);
                await store.MarkFailedAsync(message.Id, ex.Message, ct);
                break;
            }
        }

        return applied;
    }

    private async Task ApplyAsync(
        OutboxMessage message,
        CancellationToken ct)
    {
        if (message.Type != UsageEventType)
            throw new InvalidOperationException($"Unknown outbox event type '{message.Type}'.");

        var delta = JsonSerializer.Deserialize<UsageDelta>(message.Payload)
            ?? throw new InvalidOperationException("The outbox payload is empty.");

        await projection.ApplyAsync(delta, message.Sequence, ct);
    }
}
