using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Storage.Application.Abstractions.Messaging;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Configuration;
using NovaCore.Storage.Application.Features.Resources.Commands.UploadResource;
using NovaCore.Storage.Application.Features.Usage.DTOs;
using NovaCore.Storage.Domain.Usage;

namespace NovaCore.Storage.UnitTests.Application.Resources;

public class UploadResourceHandlerTests
{
    private readonly ICurrentTenant _tenant = Substitute.For<ICurrentTenant>();
    private readonly ICurrentUserService _user = Substitute.For<ICurrentUserService>();
    private readonly IQuotaService _quota = Substitute.For<IQuotaService>();
    private readonly IResourceWriteService _write = Substitute.For<IResourceWriteService>();
    private readonly IObjectStorage _storage = Substitute.For<IObjectStorage>();
    private readonly IImageProcessor _images = Substitute.For<IImageProcessor>();
    private readonly IUsageEventPublisher _usage = Substitute.For<IUsageEventPublisher>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly StorageLimitsOptions _limits = new();
    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _reservationId = Guid.NewGuid();

    public UploadResourceHandlerTests()
    {
        _tenant.Id.Returns(_tenantId);
        _user.GetUserId().Returns(_userId);
        _storage.Provider.Returns(StorageProvider.MinIo);
        _storage
            .PutAsync(default!, default!, default!, default, default!, default)
            .ReturnsForAnyArgs(new StoredObjectInfo(100, "sum", null));
        _quota
            .TryReserveAsync(default, default, default, default!, default)
            .ReturnsForAnyArgs(new QuotaReservationResult(Evaluation(true), _reservationId));
    }

    private UploadResourceHandler Handler() => new(
        _tenant,
        _user,
        _quota,
        _write,
        _storage,
        _images,
        _usage,
        _unitOfWork,
        Options.Create(_limits));

    private static QuotaEvaluation Evaluation(bool allowed) => new(
        allowed,
        0,
        100,
        100,
        1000,
        900,
        10);

    private static UploadResourceCommand Command(string mimeType = "application/pdf") => new(
        null,
        null,
        OwnerType.User,
        ResourceType.Document,
        "invoices",
        "invoice.pdf",
        mimeType,
        ResourceVisibility.Private,
        100,
        new MemoryStream(new byte[100]));

    [Fact]
    public async Task Handle_StoresPersistsAndCommitsReservation()
    {
        var result = await Handler().Handle(Command(), default);

        result.Status.ShouldBe(ResourceStatus.Active);
        result.VersionNo.ShouldBe(1);
        await _write.Received(1).AddAsync(Arg.Any<Resource>(), Arg.Any<CancellationToken>());
        await _write.Received(1).AddObjectAsync(Arg.Any<StorageObject>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        await _quota.Received(1).CommitAsync(_tenantId, _reservationId, Arg.Any<CancellationToken>());
        await _usage.Received(1).PublishAsync(
            Arg.Is<UsageDelta>(d => d!.OriginalBytes == 100 && d.ResourceCount == 1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RejectsWhenQuotaDenied()
    {
        _quota
            .TryReserveAsync(default, default, default, default!, default)
            .ReturnsForAnyArgs(new QuotaReservationResult(Evaluation(false), null));

        await Should.ThrowAsync<BadRequestException>(() => Handler().Handle(Command(), default));

        await _storage.DidNotReceiveWithAnyArgs().PutAsync(default!, default!, default!, default, default!, default);
    }

    [Fact]
    public async Task Handle_RejectsMimeTypeOutsideAllowList()
    {
        _limits.AllowedMimeTypes = ["image/png"];

        await Should.ThrowAsync<BadRequestException>(() => Handler().Handle(Command(), default));
    }

    [Fact]
    public async Task Handle_RemovesObjectsAndReleasesReservationOnFailure()
    {
        _unitOfWork
            .SaveChangesAsync(default)
            .ReturnsForAnyArgs(Task.FromException<int>(new InvalidOperationException("db down")));

        await Should.ThrowAsync<InvalidOperationException>(() => Handler().Handle(Command(), default));

        await _storage.ReceivedWithAnyArgs(1).DeleteAsync(default!, default!, default);
        await _quota.Received(1).ReleaseAsync(_tenantId, _reservationId, Arg.Any<CancellationToken>());
        await _quota.DidNotReceiveWithAnyArgs().CommitAsync(default, default, default);
    }

    [Fact]
    public async Task Handle_RequiresOwnerForServiceCaller()
    {
        _user.GetUserId().Returns((Guid?)null);

        await Should.ThrowAsync<BadRequestException>(() => Handler().Handle(Command(), default));
    }
}
