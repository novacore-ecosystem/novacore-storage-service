namespace NovaCore.Storage.Application.Features.Usage.Queries.CheckQuota;

public sealed class CheckQuotaValidator : AbstractValidator<CheckQuotaQuery>
{
    public CheckQuotaValidator()
    {
        RuleFor(x => x.Files)
            .NotEmpty()
            .Must(files => files.Count <= 1000);

        RuleForEach(x => x.Files)
            .ChildRules(file => file.RuleFor(f => f.Size).GreaterThan(0));
    }
}
