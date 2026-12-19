namespace NovaCore.Storage.Application.Features.Resources.Commands.UploadResource;

public sealed class UploadResourceValidator : AbstractValidator<UploadResourceCommand>
{
    public UploadResourceValidator()
    {
        RuleFor(x => x.Size)
            .GreaterThan(0);

        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(FileName.MaxLength);

        RuleFor(x => x.Category)
            .NotEmpty()
            .MaximumLength(ResourceCategory.MaxLength);

        RuleFor(x => x.MimeType)
            .NotEmpty()
            .MaximumLength(MimeType.MaxLength);

        RuleFor(x => x.AppId)
            .NotEqual(Guid.Empty)
            .When(x => x.AppId is not null);

        RuleFor(x => x.Type)
            .IsInEnum();
    }
}
