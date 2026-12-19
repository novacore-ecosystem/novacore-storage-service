using NovaCore.Storage.UnitTests.Domain.Folders;
using NovaCore.Storage.UnitTests.Domain.Resources;

namespace NovaCore.Storage.UnitTests.Domain.Library;

public class LibraryTests
{
    private static Tag NewTag(Guid tenantId) => Tag.Create(
        tenantId,
        null,
        TagName.Create("urgent"));

    [Fact]
    public void ResourceTag_LinksTagAndResourceOfSameTenant()
    {
        var resource = ResourceBuilder.Active();

        var link = ResourceTag.Create(
            NewTag(resource.TenantId),
            resource);

        link.ResourceId.ShouldBe(resource.Id);
    }

    [Fact]
    public void ResourceTag_RejectsOtherTenant()
    {
        var resource = ResourceBuilder.Active();

        Should.Throw<Exception>(() => ResourceTag.Create(
            NewTag(Guid.NewGuid()),
            resource));
    }

    [Fact]
    public void FolderTag_RejectsOtherTenant()
    {
        var folder = FolderTests.NewFolder();

        Should.Throw<Exception>(() => FolderTag.Create(
            NewTag(Guid.NewGuid()),
            folder));
    }

    [Fact]
    public void Shortcut_ReferencesResourceWithoutCopying()
    {
        var resource = ResourceBuilder.Active();

        var shortcut = ResourceShortcut.Create(
            Guid.NewGuid(),
            resource,
            ShortcutKind.Favorite,
            null);

        shortcut.ResourceId.ShouldBe(resource.Id);
        shortcut.Kind.ShouldBe(ShortcutKind.Favorite);
    }

    [Fact]
    public void Shortcut_RejectsDeletedResource()
    {
        var resource = ResourceBuilder.Active();
        resource.MarkDeleted();

        Should.Throw<Exception>(() => ResourceShortcut.Create(
            Guid.NewGuid(),
            resource,
            ShortcutKind.Pinned,
            null));
    }

    [Fact]
    public void Tag_KeepsNullAppAsTenantWide()
    {
        NewTag(Guid.NewGuid()).AppId.ShouldBeNull();
    }
}
