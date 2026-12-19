namespace NovaCore.Storage.Domain.Entities.Usage;

/// <summary>
/// Predictive result of a quota check; it does not hold any capacity
/// </summary>
/// <param name="Allowed">Whether the projected usage fits the limit</param>
/// <param name="CurrentUsage">Bytes used now</param>
/// <param name="RequestedUsage">Bytes the request would add</param>
/// <param name="ProjectedUsage">Bytes used after the request</param>
/// <param name="QuotaLimit">Configured limit in bytes</param>
/// <param name="RemainingAfterUpload">Bytes left after the request, never below zero</param>
/// <param name="UsagePercentage">Projected usage as a percentage of the limit</param>
public sealed record QuotaEvaluation(
    bool Allowed,
    long CurrentUsage,
    long RequestedUsage,
    long ProjectedUsage,
    long QuotaLimit,
    long RemainingAfterUpload,
    double UsagePercentage);
