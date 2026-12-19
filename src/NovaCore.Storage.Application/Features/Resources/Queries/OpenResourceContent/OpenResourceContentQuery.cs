using NovaCore.Storage.Application.Abstractions.Storage;

namespace NovaCore.Storage.Application.Features.Resources.Queries.OpenResourceContent;

public sealed record OpenResourceContentQuery(
    Guid ResourceId,
    string? Variant,
    ByteRange? Range) : IQuery<OpenResourceContentResult>;
