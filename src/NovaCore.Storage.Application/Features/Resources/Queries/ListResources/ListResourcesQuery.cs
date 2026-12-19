using NovaCore.Storage.Application.Features.Resources.DTOs;

namespace NovaCore.Storage.Application.Features.Resources.Queries.ListResources;

public sealed record ListResourcesQuery(
    Guid? AppId,
    Guid? OwnerId,
    ResourceType? Type,
    Guid? FolderId,
    int PageNumber = 1,
    int PageSize = 20) : IQuery<PaginatedResult<ResourceDto>>;
