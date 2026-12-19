using NovaCore.Storage.UnitTests.Domain.Resources;

namespace NovaCore.Storage.UnitTests.Domain.Storage;

public class StorageObjectTests
{
    private static StorageObject Pending(string? variant = null) => StorageObject.Create(
        ResourceBuilder.Active(),
        1,
        StorageProvider.MinIo,
        "bucket",
        "key",
        variant,
        MimeType.Create("image/webp"));

    [Fact]
    public void Create_OriginalWhenNoVariant()
    {
        var item = Pending();

        item.ObjectType.ShouldBe(StorageObjectType.Original);
        item.Status.ShouldBe(StorageObjectStatus.Pending);
    }

    [Fact]
    public void Create_VariantWhenNamed()
    {
        Pending("thumbnail").ObjectType.ShouldBe(StorageObjectType.Variant);
    }

    [Fact]
    public void MarkStored_SetsSizeChecksumAndStatus()
    {
        var item = Pending();

        item.MarkStored(
            10,
            "sum",
            "v1");

        item.Status.ShouldBe(StorageObjectStatus.Stored);
        item.Size.ShouldBe(10);
        item.Checksum.ShouldBe("sum");
    }

    [Fact]
    public void MarkMissing_RequiresStored()
    {
        var item = Pending();

        Should.Throw<Exception>(() => item.MarkMissing());
    }

    [Fact]
    public void MarkStored_RejectsDeletedObject()
    {
        var item = Pending();
        item.MarkDeleted();

        Should.Throw<Exception>(() => item.MarkStored(
            1,
            null,
            null));
    }
}
