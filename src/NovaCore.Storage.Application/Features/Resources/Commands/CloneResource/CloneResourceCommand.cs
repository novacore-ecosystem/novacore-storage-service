namespace NovaCore.Storage.Application.Features.Resources.Commands.CloneResource;

public sealed record CloneResourceCommand(
    Guid ResourceId,
    Guid? TargetTenantId,
    Guid? TargetAppId,
    Guid TargetOwnerId,
    OwnerType TargetOwnerType) : ICommand<Guid>;
