namespace NovaCore.Storage.Application.Features.Resources.DTOs;

public sealed record StorageObjectRef(
    Guid ResourceId,
    Guid TenantId,
    string BucketName,
    string ObjectKey,
    string ContentType,
    long Size,
    string FileName,
    ResourceVisibility Visibility);
