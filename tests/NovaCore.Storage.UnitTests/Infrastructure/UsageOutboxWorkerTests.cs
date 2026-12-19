using System.Text.Json;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using NovaCore.Storage.Application.Abstractions.Messaging;
using NovaCore.Storage.Application.Abstractions.Persistence.Outbox;
using NovaCore.Storage.Application.Abstractions.Usage;
using NovaCore.Storage.Infrastructure.BackgroundJobs;
using NovaCore.Storage.Infrastructure.ReadModels;

namespace NovaCore.Storage.UnitTests.Infrastructure;

public class UsageOutboxWorkerTests
{
    private readonly IOutboxStore _store = Substitute.For<IOutboxStore>();
    private readonly IUsageProjection _projection = Substitute.For<IUsageProjection>();

    private UsageOutboxWorker Worker()
    {
        var provider = new ServiceCollection()
            .AddSingleton(_store)
            .BuildServiceProvider();

        return new UsageOutboxWorker(
            provider.GetRequiredService<IServiceScopeFactory>(),
            _projection,
            Options.Create(new MongoUsageOptions()),
            NullLogger<UsageOutboxWorker>.Instance);
    }

    private static OutboxMessage Message(
        long sequence,
        string type = UsageOutboxWorker.UsageEventType)
    {
        var delta = new UsageDelta(
            Guid.NewGuid(),
            null,
            null,
            ResourceType.Document,
            10,
            0,
            1);

        return new OutboxMessage(
            Guid.NewGuid(),
            sequence,
            type,
            JsonSerializer.Serialize(delta),
            0);
    }

    [Fact]
    public async Task ProcessBatch_AppliesInOrderAndMarksProcessed()
    {
        var first = Message(1);
        var second = Message(2);
        _store.FetchPendingAsync(default, default, default).ReturnsForAnyArgs(new[] { first, second });

        var applied = await Worker().ProcessBatchAsync(default);

        applied.ShouldBe(2);
        Received.InOrder(() =>
        {
            _projection.ApplyAsync(Arg.Any<UsageDelta>(), 1, Arg.Any<CancellationToken>());
            _projection.ApplyAsync(Arg.Any<UsageDelta>(), 2, Arg.Any<CancellationToken>());
        });
        await _store.Received(1).MarkProcessedAsync(first.Id, Arg.Any<CancellationToken>());
        await _store.Received(1).MarkProcessedAsync(second.Id, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ProcessBatch_StopsAtFirstFailureSoLaterEventsDoNotOvertake()
    {
        var bad = Message(1, "unknown.v1");
        var later = Message(2);
        _store.FetchPendingAsync(default, default, default).ReturnsForAnyArgs(new[] { bad, later });

        var applied = await Worker().ProcessBatchAsync(default);

        applied.ShouldBe(0);
        await _store.Received(1).MarkFailedAsync(bad.Id, Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _projection.DidNotReceiveWithAnyArgs().ApplyAsync(default!, default, default);
    }
}
