namespace NovaCore.Storage.Application.Features.Resources.Queries.GetSignedUrl;

public sealed record SignedUrlResult(
    string Url,
    DateTime ExpiresAt);
