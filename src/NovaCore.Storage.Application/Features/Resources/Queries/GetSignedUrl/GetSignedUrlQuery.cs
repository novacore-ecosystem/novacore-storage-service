namespace NovaCore.Storage.Application.Features.Resources.Queries.GetSignedUrl;

public sealed record GetSignedUrlQuery(
    Guid ResourceId,
    string? Variant,
    int LifetimeSeconds = 300) : IQuery<SignedUrlResult>;
