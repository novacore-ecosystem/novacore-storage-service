namespace NovaCore.Storage.UnitTests.Domain.Folders;

public class FolderTests
{
    public static Folder NewFolder(Guid? tenantId = null) => Folder.Create(
        tenantId ?? Guid.NewGuid(),
        null,
        Guid.NewGuid(),
        null,
        FolderName.Create("Reports"));

    [Fact]
    public void MoveTo_RejectsItself()
    {
        var folder = NewFolder();

        Should.Throw<Exception>(() => folder.MoveTo(folder.Id));
    }

    [Fact]
    public void MoveTo_ChangesParentAndRootAgain()
    {
        var folder = NewFolder();
        var parentId = Guid.NewGuid();

        folder.MoveTo(parentId);
        folder.ParentId.ShouldBe(parentId);

        folder.MoveTo(null);
        folder.ParentId.ShouldBeNull();
    }

    [Fact]
    public void Rename_ChangesName()
    {
        var folder = NewFolder();

        folder.Rename(FolderName.Create("Archive"));

        folder.Name.Value.ShouldBe("Archive");
    }

    [Fact]
    public void MarkDeleted_BlocksFurtherChanges()
    {
        var folder = NewFolder();

        folder.MarkDeleted();

        folder.IsDeleted.ShouldBeTrue();
        Should.Throw<Exception>(() => folder.Rename(FolderName.Create("x")));
    }

    [Fact]
    public void AssignApp_AcceptsNullAndRejectsEmpty()
    {
        var folder = NewFolder();

        folder.AssignApp(null);

        Should.Throw<Exception>(() => folder.AssignApp(Guid.Empty));
    }
}
