using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Common;

namespace NovaCore.Storage.Application.Features.Resources.Commands.RenameResource;

public sealed class RenameResourceHandler(
    ICurrentTenant currentTenant,
    IResourceWriteService resourceWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<RenameResourceCommand>
{
    public async Task Handle(
        RenameResourceCommand request,
        CancellationToken ct = default)
    {
        var resource = await resourceWriteService.FindAsync(
            currentTenant.GetRequiredId(),
            request.ResourceId,
            ct)
            ?? throw new NotFoundException(nameof(Resource), request.ResourceId);

        resource.Rename(FileName.Create(request.FileName));

        await unitOfWork.SaveChangesAsync(ct);
    }
}
