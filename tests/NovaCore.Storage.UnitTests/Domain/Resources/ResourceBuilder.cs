namespace NovaCore.Storage.UnitTests.Domain.Resources;

public static class ResourceBuilder
{
    public static Resource Pending(Guid? appId = null) => Resource.Create(
        Guid.NewGuid(),
        appId,
        Guid.NewGuid(),
        OwnerType.User,
        ResourceType.Document,
        ResourceCategory.Create("invoices"),
        FileName.Create("invoice.pdf"),
        MimeType.Create("application/pdf"),
        ResourceVisibility.Private);

    public static Resource Active(long size = 100)
    {
        var resource = Pending();
        resource.Activate(size);

        return resource;
    }
}
