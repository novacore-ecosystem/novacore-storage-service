namespace NovaCore.Storage.Application.Abstractions.Messaging;

/// <summary>Change of usage caused by one operation</summary>
/// <param name="TenantId">Tenant id</param>
/// <param name="AppId">App id, or null</param>
/// <param name="UserId">User id, or null for a service</param>
/// <param name="ResourceType">Type of the affected resource</param>
/// <param name="OriginalBytes">Change in bytes of original content</param>
/// <param name="VariantBytes">Change in bytes of generated variants</param>
/// <param name="ResourceCount">Change in number of resources</param>
public sealed record UsageDelta(
    Guid TenantId,
    Guid? AppId,
    Guid? UserId,
    ResourceType ResourceType,
    long OriginalBytes,
    long VariantBytes,
    int ResourceCount);
