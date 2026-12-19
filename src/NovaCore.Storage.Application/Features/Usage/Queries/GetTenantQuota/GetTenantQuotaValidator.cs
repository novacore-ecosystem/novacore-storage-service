namespace NovaCore.Storage.Application.Features.Usage.Queries.GetTenantQuota;

public sealed class GetTenantQuotaValidator : AbstractValidator<GetTenantQuotaQuery>
{
    public GetTenantQuotaValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();
    }
}
