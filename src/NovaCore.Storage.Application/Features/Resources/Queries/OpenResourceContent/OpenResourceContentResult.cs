using NovaCore.Storage.Application.Abstractions.Storage;

namespace NovaCore.Storage.Application.Features.Resources.Queries.OpenResourceContent;

public sealed record OpenResourceContentResult(
    ObjectContent Content,
    string FileName,
    ResourceVisibility Visibility);
