namespace NovaCore.Storage.Application.Features.Resources.Commands.UploadResource;

public sealed record UploadResourceCommand(
    Guid? AppId,
    Guid? OwnerId,
    OwnerType OwnerType,
    ResourceType Type,
    string Category,
    string FileName,
    string MimeType,
    ResourceVisibility Visibility,
    long Size,
    Stream Content) : ICommand<UploadResourceResult>;
