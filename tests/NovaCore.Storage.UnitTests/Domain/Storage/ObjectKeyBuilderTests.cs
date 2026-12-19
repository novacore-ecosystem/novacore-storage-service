using NovaCore.Storage.UnitTests.Domain.Resources;

namespace NovaCore.Storage.UnitTests.Domain.Storage;

public class ObjectKeyBuilderTests
{
    [Fact]
    public void Build_OrdinaryResourceUsesDatedHierarchyAndResourceId()
    {
        var resource = ResourceBuilder.Active();
        var date = resource.CreatedAt;

        var key = ObjectKeyBuilder.Build(
            resource,
            1,
            null);

        key.ShouldBe($"resources/{date:yyyy}/{date:MM}/documents/invoices/{resource.Id}/original.pdf");
    }

    [Fact]
    public void Build_NeverContainsOriginalFileName()
    {
        var resource = ResourceBuilder.Active();

        ObjectKeyBuilder.Build(resource, 1, null).ShouldNotContain("invoice.pdf");
    }

    [Fact]
    public void Build_LaterVersionsGetSuffix()
    {
        var resource = ResourceBuilder.Active();

        ObjectKeyBuilder.Build(resource, 2, null).ShouldEndWith("/original-v2.pdf");
    }

    [Fact]
    public void Build_VariantIsWebp()
    {
        var resource = ResourceBuilder.Active();

        ObjectKeyBuilder.Build(resource, 1, "thumbnail").ShouldEndWith("/thumbnail.webp");
    }

    [Fact]
    public void Build_UserAvatarUsesUserHierarchy()
    {
        var ownerId = Guid.NewGuid();
        var avatar = Resource.Create(
            Guid.NewGuid(),
            null,
            ownerId,
            OwnerType.User,
            ResourceType.Image,
            ResourceCategory.Create("avatars"),
            FileName.Create("me.jpg"),
            MimeType.Create("image/jpeg"),
            ResourceVisibility.Private);

        ObjectKeyBuilder.Build(avatar, 1, "small").ShouldBe($"users/{ownerId}/avatars/small.webp");
    }

    [Fact]
    public void Build_UnsafeExtensionFallsBackToBin()
    {
        var resource = Resource.Create(
            Guid.NewGuid(),
            null,
            Guid.NewGuid(),
            OwnerType.Service,
            ResourceType.Other,
            ResourceCategory.Create("misc"),
            FileName.Create("file.p$f"),
            MimeType.Create("application/octet-stream"),
            ResourceVisibility.Private);

        ObjectKeyBuilder.Build(resource, 1, null).ShouldEndWith("/original.bin");
    }

    [Fact]
    public void BucketName_IsPerTenant()
    {
        var tenantId = Guid.NewGuid();

        ObjectKeyBuilder.BucketName(tenantId).ShouldBe($"nova-{tenantId:N}");
    }
}
