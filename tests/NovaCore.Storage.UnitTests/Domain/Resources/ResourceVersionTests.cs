namespace NovaCore.Storage.UnitTests.Domain.Resources;

public class ResourceVersionTests
{
    [Fact]
    public void Create_CapturesCurrentContentOfResource()
    {
        var resource = ResourceBuilder.Active(300);
        var userId = Guid.NewGuid();

        var version = ResourceVersion.Create(
            resource,
            userId,
            "abc");

        version.ResourceId.ShouldBe(resource.Id);
        version.VersionNo.ShouldBe(1);
        version.Size.ShouldBe(300);
        version.CreatedBy.ShouldBe(userId);
    }

    [Fact]
    public void Create_RejectsResourceWithoutContent()
    {
        var resource = ResourceBuilder.Pending();

        Should.Throw<Exception>(() => ResourceVersion.Create(
            resource,
            Guid.NewGuid(),
            null));
    }
}
