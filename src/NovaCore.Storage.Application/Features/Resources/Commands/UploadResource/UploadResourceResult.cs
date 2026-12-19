namespace NovaCore.Storage.Application.Features.Resources.Commands.UploadResource;

public sealed record UploadResourceResult(
    Guid ResourceId,
    string FileName,
    string MimeType,
    long Size,
    ResourceStatus Status,
    int VersionNo);
