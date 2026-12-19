using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Abstractions.Security;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Features.Resources.DTOs;
using NovaCore.Storage.Application.Features.Resources.Queries.GetSignedUrl;
using NovaCore.Storage.Application.Features.Usage.Queries.CheckQuota;
using NovaCore.Storage.Domain.Entities.Usage;

namespace NovaCore.Storage.UnitTests.Application.Usage;

public class QueryHandlersTests
{
    private readonly ICallerContext _caller = Substitute.For<ICallerContext>();

    private readonly Guid _tenantId = Guid.NewGuid();

    public QueryHandlersTests() => _caller.TenantId.Returns(_tenantId);

    [Fact]
    public async Task CheckQuota_PassesSizesOnlyAndReturnsPrediction()
    {
        var quota = Substitute.For<IQuotaService>();
        var expected = new QuotaEvaluation(true, 0, 30, 30, 100, 70, 30);
        quota
            .CheckAsync(default, default, default!, default)
            .ReturnsForAnyArgs(expected);
        var handler = new CheckQuotaHandler(_caller, quota);

        var result = await handler.Handle(
            new CheckQuotaQuery(null, [new("a.pdf", 10), new("b.png", 20)]),
            default);

        result.ShouldBe(expected);
        await quota.Received(1).CheckAsync(
            _tenantId,
            null,
            Arg.Is<IReadOnlyCollection<long>>(s => s!.SequenceEqual(new long[] { 10, 20 })),
            Arg.Any<CancellationToken>());
        await quota.DidNotReceiveWithAnyArgs().TryReserveAsync(default, default, default, default!, default);
    }

    [Fact]
    public async Task GetSignedUrl_ReturnsUrlWithExpiry()
    {
        var read = Substitute.For<IResourceReadService>();
        var storage = Substitute.For<IObjectStorage>();
        var resourceId = Guid.NewGuid();
        read
            .FindObjectAsync(_tenantId, resourceId, null, Arg.Any<CancellationToken>())
            .Returns(new StorageObjectRef(resourceId, _tenantId, "b", "k", "image/png", 1, "a.png", ResourceVisibility.Private));
        storage
            .CreateSignedUrlAsync("b", "k", TimeSpan.FromSeconds(60), Arg.Any<CancellationToken>())
            .Returns("https://signed");
        var now = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var time = Substitute.For<TimeProvider>();
        time.GetUtcNow().Returns(now);
        var handler = new GetSignedUrlHandler(_caller, read, storage, time);

        var result = await handler.Handle(new GetSignedUrlQuery(resourceId, null, 60), default);

        result.Url.ShouldBe("https://signed");
        result.ExpiresAt.ShouldBe(now.UtcDateTime.AddSeconds(60));
    }
}
