using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Application.Features.Usage.Queries.GetTenantQuota;

public sealed record GetTenantQuotaQuery(
    Guid TenantId,
    Guid? AppId) : IQuery<QuotaConfigurationDto>;
