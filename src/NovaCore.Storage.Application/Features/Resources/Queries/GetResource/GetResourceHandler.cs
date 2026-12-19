using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Features.Resources.DTOs;

namespace NovaCore.Storage.Application.Features.Resources.Queries.GetResource;

public sealed class GetResourceHandler(
    ICurrentTenant currentTenant,
    IResourceReadService resourceReadService) : IQueryHandler<GetResourceQuery, ResourceDto>
{
    public async Task<ResourceDto> Handle(
        GetResourceQuery request,
        CancellationToken ct = default)
    {
        var resource = await resourceReadService.GetAsync(
            currentTenant.GetRequiredId(),
            request.ResourceId,
            ct)
            ?? throw new NotFoundException(nameof(Resource), request.ResourceId);

        return resource;
    }
}
