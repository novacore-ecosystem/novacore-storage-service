namespace NovaCore.Storage.Application.Features.Usage.Commands.PatchTenantQuota;

public sealed class PatchTenantQuotaValidator : AbstractValidator<PatchTenantQuotaCommand>
{
    public PatchTenantQuotaValidator()
    {
        RuleFor(x => x.TenantId)
            .NotEmpty();

        RuleFor(x => x.AppId)
            .NotEqual(Guid.Empty)
            .When(x => x.AppId is not null);

        RuleFor(x => x.QuotaBytes)
            .GreaterThan(0)
            .When(x => x.QuotaBytes is not null);

        RuleFor(x => x.MaxFileSizeBytes)
            .GreaterThan(0)
            .When(x => x.MaxFileSizeBytes is not null);
    }
}
