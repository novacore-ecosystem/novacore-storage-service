using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Common.Permissions;
using NovaCore.Storage.Application.Features.Usage.Commands.PatchTenantQuota;
using NovaCore.Storage.Application.Features.Usage.Commands.ResetTenantQuota;
using NovaCore.Storage.Application.Features.Usage.Queries.GetTenantQuota;

namespace NovaCore.Storage.UnitTests.Application.Features.Usage;

public class TenantQuotaHandlersTests
{
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IQuotaConfigurationService _quotas = Substitute.For<IQuotaConfigurationService>();

    private void Grant(params string[] permissions)
        => _currentUser.GetPermissions().Returns(permissions.ToHashSet());

    [Fact]
    public async Task Patch_WithoutCrossTenantGrant_IsForbidden()
    {
        Grant(StoragePermissions.QuotaManage);
        var handler = new PatchTenantQuotaHandler(_currentUser, _quotas);

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(
            new PatchTenantQuotaCommand(
                Guid.NewGuid(),
                null,
                1_000,
                null)));

        await _quotas
            .DidNotReceiveWithAnyArgs()
            .PatchAsync(default, default, default, default, default);
    }

    [Fact]
    public async Task Patch_WithGrant_PassesOnlyTheGivenLimits()
    {
        Grant(StoragePermissions.CrossTenant);
        var tenantId = Guid.NewGuid();
        var handler = new PatchTenantQuotaHandler(_currentUser, _quotas);

        await handler.Handle(new PatchTenantQuotaCommand(
            tenantId,
            null,
            2_000,
            null));

        await _quotas
            .Received(1)
            .PatchAsync(
                tenantId,
                null,
                2_000,
                null,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Reset_WithoutCrossTenantGrant_IsForbidden()
    {
        Grant();
        var handler = new ResetTenantQuotaHandler(_currentUser, _quotas);

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(
            new ResetTenantQuotaCommand(Guid.NewGuid(), null)));
    }

    [Fact]
    public async Task Get_WithoutCrossTenantGrant_IsForbidden()
    {
        Grant(StoragePermissions.UsageRead);
        var handler = new GetTenantQuotaHandler(_currentUser, _quotas);

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(
            new GetTenantQuotaQuery(Guid.NewGuid(), null)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void PatchValidator_NonPositiveLimit_IsInvalid(long value)
    {
        var validator = new PatchTenantQuotaValidator();

        var result = validator.Validate(new PatchTenantQuotaCommand(
            Guid.NewGuid(),
            null,
            value,
            null));

        result.IsValid.ShouldBeFalse();
    }

    [Fact]
    public void PatchValidator_OneLimitOnly_IsValid()
    {
        var validator = new PatchTenantQuotaValidator();

        var result = validator.Validate(new PatchTenantQuotaCommand(
            Guid.NewGuid(),
            null,
            null,
            1_000));

        result.IsValid.ShouldBeTrue();
    }
}
