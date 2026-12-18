namespace NovaCore.Storage.UnitTests.Domain.Resources;

public class ResourceTests
{
    [Fact]
    public void Create_StartsPendingWithoutVersion()
    {
        var resource = ResourceBuilder.Pending();

        resource.Status.ShouldBe(ResourceStatus.Pending);
        resource.CurrentVersionNo.ShouldBe(0);
        resource.Id.ShouldNotBe(Guid.Empty);
    }

    [Fact]
    public void Create_KeepsNullAppAsNotManagedByApp()
    {
        ResourceBuilder.Pending().AppId.ShouldBeNull();
    }

    [Fact]
    public void Create_RejectsEmptyAppId()
    {
        Should.Throw<Exception>(() => ResourceBuilder.Pending(Guid.Empty));
    }

    [Fact]
    public void Activate_SetsSizeAndFirstVersion()
    {
        var resource = ResourceBuilder.Pending();

        var versionNo = resource.Activate(2048);

        versionNo.ShouldBe(1);
        resource.Size.ShouldBe(2048);
        resource.Status.ShouldBe(ResourceStatus.Active);
    }

    [Fact]
    public void Activate_RejectsActiveResource()
    {
        var resource = ResourceBuilder.Active();

        Should.Throw<Exception>(() => resource.Activate(1));
    }

    [Fact]
    public void ReplaceContent_IncrementsVersionAndUpdatesSize()
    {
        var resource = ResourceBuilder.Active();

        var versionNo = resource.ReplaceContent(
            500,
            MimeType.Create("application/zip"));

        versionNo.ShouldBe(2);
        resource.Size.ShouldBe(500);
        resource.MimeType.Value.ShouldBe("application/zip");
    }

    [Fact]
    public void ReplaceContent_RejectsPendingResource()
    {
        var resource = ResourceBuilder.Pending();

        Should.Throw<Exception>(() => resource.ReplaceContent(
            1,
            MimeType.Create("text/plain")));
    }

    [Fact]
    public void AssignApp_MovesBetweenAppsAndBackToNone()
    {
        var resource = ResourceBuilder.Active();
        var appId = Guid.NewGuid();

        resource.AssignApp(appId);
        resource.AppId.ShouldBe(appId);

        resource.AssignApp(null);
        resource.AppId.ShouldBeNull();
    }

    [Fact]
    public void Clone_CopiesDescriptorsAsPendingForTarget()
    {
        var resource = ResourceBuilder.Active();
        var tenantId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();

        var copy = resource.Clone(
            tenantId,
            null,
            ownerId,
            OwnerType.Tenant);

        copy.Id.ShouldNotBe(resource.Id);
        copy.Status.ShouldBe(ResourceStatus.Pending);
        copy.TenantId.ShouldBe(tenantId);
        copy.OwnerId.ShouldBe(ownerId);
        copy.FileName.Value.ShouldBe(resource.FileName.Value);
    }

    [Fact]
    public void Clone_RejectsPendingResource()
    {
        var resource = ResourceBuilder.Pending();

        Should.Throw<Exception>(() => resource.Clone(
            Guid.NewGuid(),
            null,
            Guid.NewGuid(),
            OwnerType.User));
    }

    [Fact]
    public void MarkDeleted_IsSoftAndIdempotent()
    {
        var resource = ResourceBuilder.Active();

        resource.MarkDeleted();
        var deletedAt = resource.DeletedAt;
        resource.MarkDeleted();

        resource.IsDeleted.ShouldBeTrue();
        resource.Status.ShouldBe(ResourceStatus.Deleted);
        resource.DeletedAt.ShouldBe(deletedAt);
    }

    [Fact]
    public void Rename_RejectsDeletedResource()
    {
        var resource = ResourceBuilder.Active();
        resource.MarkDeleted();

        Should.Throw<Exception>(() => resource.Rename(FileName.Create("a.pdf")));
    }
}
