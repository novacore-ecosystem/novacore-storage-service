using NovaCore.Storage.UnitTests.Domain.Resources;

namespace NovaCore.Storage.UnitTests.Domain.Folders;

public class FolderResourceTests
{
    [Fact]
    public void Create_LinksFolderAndResourceOfSameTenant()
    {
        var resource = ResourceBuilder.Active();
        var folder = FolderTests.NewFolder(resource.TenantId);

        var link = FolderResource.Create(
            folder,
            resource,
            Guid.NewGuid());

        link.FolderId.ShouldBe(folder.Id);
        link.ResourceId.ShouldBe(resource.Id);
    }

    [Fact]
    public void Create_RejectsOtherTenant()
    {
        var resource = ResourceBuilder.Active();
        var folder = FolderTests.NewFolder();

        Should.Throw<Exception>(() => FolderResource.Create(
            folder,
            resource,
            Guid.NewGuid()));
    }

    [Fact]
    public void Create_RejectsDeletedResource()
    {
        var resource = ResourceBuilder.Active();
        var folder = FolderTests.NewFolder(resource.TenantId);
        resource.MarkDeleted();

        Should.Throw<Exception>(() => FolderResource.Create(
            folder,
            resource,
            Guid.NewGuid()));
    }
}
