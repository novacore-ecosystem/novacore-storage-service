namespace NovaCore.Storage.Application.Features.Resources.DTOs;

public sealed record ResourceDto(
    Guid ResourceId,
    Guid? AppId,
    Guid OwnerId,
    OwnerType OwnerType,
    ResourceType Type,
    string Category,
    string FileName,
    string MimeType,
    long Size,
    ResourceStatus Status,
    ResourceVisibility Visibility,
    int CurrentVersionNo,
    DateTime CreatedAt,
    DateTime UpdatedAt);
