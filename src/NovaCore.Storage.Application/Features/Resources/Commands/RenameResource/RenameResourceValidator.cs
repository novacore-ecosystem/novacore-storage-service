namespace NovaCore.Storage.Application.Features.Resources.Commands.RenameResource;

public sealed class RenameResourceValidator : AbstractValidator<RenameResourceCommand>
{
    public RenameResourceValidator()
    {
        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(FileName.MaxLength);
    }
}
