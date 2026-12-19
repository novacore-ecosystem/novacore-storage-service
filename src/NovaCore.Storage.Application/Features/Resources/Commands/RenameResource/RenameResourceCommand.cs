namespace NovaCore.Storage.Application.Features.Resources.Commands.RenameResource;

public sealed record RenameResourceCommand(
    Guid ResourceId,
    string FileName) : ICommand;
