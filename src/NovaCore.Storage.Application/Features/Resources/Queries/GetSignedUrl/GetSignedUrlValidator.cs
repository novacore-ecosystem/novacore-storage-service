namespace NovaCore.Storage.Application.Features.Resources.Queries.GetSignedUrl;

public sealed class GetSignedUrlValidator : AbstractValidator<GetSignedUrlQuery>
{
    public GetSignedUrlValidator()
    {
        RuleFor(x => x.LifetimeSeconds)
            .InclusiveBetween(30, 3600);
    }
}
