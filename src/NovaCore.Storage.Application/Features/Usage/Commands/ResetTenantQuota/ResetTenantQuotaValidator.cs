namespace NovaCore.Storage.Application.Features.Usage.Commands.ResetTenantQuota;

public sealed class ResetTenantQuotaValidator : AbstractValidator<ResetTenantQuotaCommand>
{
    public ResetTenantQuotaValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();
    }
}
