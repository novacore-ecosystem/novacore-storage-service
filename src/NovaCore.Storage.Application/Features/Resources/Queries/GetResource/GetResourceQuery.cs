using NovaCore.Storage.Application.Features.Resources.DTOs;

namespace NovaCore.Storage.Application.Features.Resources.Queries.GetResource;

public sealed record GetResourceQuery(Guid ResourceId) : IQuery<ResourceDto>;
