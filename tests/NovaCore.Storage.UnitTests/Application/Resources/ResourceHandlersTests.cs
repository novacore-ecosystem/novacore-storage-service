using Microsoft.Extensions.Logging.Abstractions;

using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Storage.Application.Abstractions.Messaging;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Application.Common.Permissions;
using NovaCore.Storage.Application.Features.Resources.Commands.CloneResource;
using NovaCore.Storage.Application.Features.Resources.Commands.DeleteResource;
using NovaCore.Storage.Application.Features.Resources.Commands.RenameResource;
using NovaCore.Storage.Application.Features.Usage.DTOs;
using NovaCore.Storage.Domain.Usage;
using NovaCore.Storage.UnitTests.Domain.Resources;

using Resource = NovaCore.Storage.Domain.Resources.Resource;

namespace NovaCore.Storage.UnitTests.Application.Resources;

public class ResourceHandlersTests
{
    private readonly ICurrentTenant _tenant = Substitute.For<ICurrentTenant>();
    private readonly ICurrentUserService _user = Substitute.For<ICurrentUserService>();
    private readonly IResourceWriteService _write = Substitute.For<IResourceWriteService>();
    private readonly IQuotaService _quota = Substitute.For<IQuotaService>();
    private readonly IObjectStorage _storage = Substitute.For<IObjectStorage>();
    private readonly IUsageEventPublisher _usage = Substitute.For<IUsageEventPublisher>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly Resource _resource = ResourceBuilder.Active(100);
    private readonly StorageObject _original;
    private readonly StorageObject _thumb;

    public ResourceHandlersTests()
    {
        _tenant.Id.Returns(_resource.TenantId);
        _user.GetUserId().Returns(Guid.NewGuid());
        _storage.Provider.Returns(StorageProvider.MinIo);
        _original = Stored(null, 100);
        _thumb = Stored("thumbnail", 10);
        _write.FindAsync(_resource.TenantId, _resource.Id, Arg.Any<CancellationToken>()).Returns(_resource);
        _write
            .GetObjectsAsync(_resource.TenantId, _resource.Id, Arg.Any<CancellationToken>())
            .Returns(new[] { _original, _thumb });
    }

    private StorageObject Stored(string? variant, long size)
    {
        var item = StorageObject.Create(
            _resource,
            1,
            StorageProvider.MinIo,
            "bucket",
            $"key-{variant ?? "original"}",
            variant,
            MimeType.Create("application/pdf"));
        item.MarkStored(size, null, null);

        return item;
    }

    [Fact]
    public async Task Delete_MarksLogicallyThenRemovesFromProvider()
    {
        var handler = new DeleteResourceHandler(_tenant, _user, _write, _storage, _usage, _unitOfWork, NullLogger<DeleteResourceHandler>.Instance);

        await handler.Handle(new DeleteResourceCommand(_resource.Id), default);

        _resource.IsDeleted.ShouldBeTrue();
        _original.Status.ShouldBe(StorageObjectStatus.Deleted);
        await _storage.ReceivedWithAnyArgs(2).DeleteAsync(default!, default!, default);
        await _usage.Received(1).PublishAsync(
            Arg.Is<UsageDelta>(d => d!.OriginalBytes == -100 && d.VariantBytes == -10 && d.ResourceCount == -1),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Delete_ThrowsNotFoundForUnknownResource()
    {
        var handler = new DeleteResourceHandler(_tenant, _user, _write, _storage, _usage, _unitOfWork, NullLogger<DeleteResourceHandler>.Instance);

        await Should.ThrowAsync<NotFoundException>(() => handler.Handle(new DeleteResourceCommand(Guid.NewGuid()), default));
    }

    [Fact]
    public async Task Delete_SucceedsEvenWhenProviderCleanupFails()
    {
        _storage
            .DeleteAsync(default!, default!, default)
            .ReturnsForAnyArgs(Task.FromException(new InvalidOperationException("provider down")));
        var handler = new DeleteResourceHandler(_tenant, _user, _write, _storage, _usage, _unitOfWork, NullLogger<DeleteResourceHandler>.Instance);

        await handler.Handle(new DeleteResourceCommand(_resource.Id), default);

        _resource.IsDeleted.ShouldBeTrue();
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Rename_ChangesNameAndSaves()
    {
        var handler = new RenameResourceHandler(_tenant, _write, _unitOfWork);

        await handler.Handle(new RenameResourceCommand(_resource.Id, "new.pdf"), default);

        _resource.FileName.Value.ShouldBe("new.pdf");
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    private CloneResourceHandler CloneHandler()
    {
        _quota
            .TryReserveAsync(default, default, default, default!, default)
            .ReturnsForAnyArgs(new QuotaReservationResult(
                new QuotaEvaluation(true, 0, 100, 100, 1000, 900, 10),
                Guid.NewGuid()));
        _storage
            .CopyAsync(default!, default!, default!, default!, default)
            .ReturnsForAnyArgs(new StoredObjectInfo(100, null, null));

        return new CloneResourceHandler(_tenant, _user, _write, _quota, _storage, _usage, _unitOfWork);
    }

    [Fact]
    public async Task Clone_CopiesEveryCurrentObjectPhysically()
    {
        var command = new CloneResourceCommand(_resource.Id, null, null, Guid.NewGuid(), OwnerType.User);

        var newId = await CloneHandler().Handle(command, default);

        newId.ShouldNotBe(_resource.Id);
        await _storage.ReceivedWithAnyArgs(2).CopyAsync(default!, default!, default!, default!, default);
        await _write.ReceivedWithAnyArgs(2).AddObjectAsync(default!, default);
    }

    [Fact]
    public async Task Clone_AcrossTenantsNeedsGrant()
    {
        var command = new CloneResourceCommand(_resource.Id, Guid.NewGuid(), null, Guid.NewGuid(), OwnerType.User);

        await Should.ThrowAsync<ForbiddenException>(() => CloneHandler().Handle(command, default));
    }

    [Fact]
    public async Task Clone_AcrossTenantsWorksWithGrant()
    {
        _user.GetPermissions().Returns(new HashSet<string> { StoragePermissions.CrossTenant });
        var targetTenantId = Guid.NewGuid();
        var command = new CloneResourceCommand(_resource.Id, targetTenantId, null, Guid.NewGuid(), OwnerType.User);

        await CloneHandler().Handle(command, default);

        await _quota.ReceivedWithAnyArgs(1).TryReserveAsync(targetTenantId, null, default, default!, default);
    }
}
