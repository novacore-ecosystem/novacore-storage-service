namespace NovaCore.Storage.Application.Features.Resources.Commands.DeleteResource;

public sealed record DeleteResourceCommand(Guid ResourceId) : ICommand;
