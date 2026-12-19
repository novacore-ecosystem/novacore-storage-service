namespace NovaCore.Storage.Application.Features.Usage.Queries.CheckQuota;

public sealed record CheckQuotaFile(
    string FileName,
    long Size);

public sealed record CheckQuotaQuery(
    Guid? AppId,
    IReadOnlyList<CheckQuotaFile> Files) : IQuery<QuotaEvaluation>;
