using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.Storage.Application.Abstractions.Persistence.Resources;
using NovaCore.Storage.Application.Common;
using NovaCore.Storage.Application.Features.Resources.DTOs;

namespace NovaCore.Storage.Application.Features.Resources.Queries.ListResources;

public sealed class ListResourcesHandler(
    ICurrentTenant currentTenant,
    IResourceReadService resourceReadService) : IQueryHandler<ListResourcesQuery, PaginatedResult<ResourceDto>>
{
    public async Task<PaginatedResult<ResourceDto>> Handle(
        ListResourcesQuery request,
        CancellationToken ct = default)
    {
        var page = await resourceReadService.SearchAsync(
            currentTenant.GetRequiredId(),
            request.AppId,
            request.OwnerId,
            request.Type,
            request.FolderId,
            request.PageNumber,
            request.PageSize,
            ct);

        return page;
    }
}
