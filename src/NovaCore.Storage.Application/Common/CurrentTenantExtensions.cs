using NovaCore.BuildingBlock.MultiTenancy.Context;

namespace NovaCore.Storage.Application.Common;

/// <summary>
/// Reads for the ambient tenant that this service needs on every call
/// </summary>
public static class CurrentTenantExtensions
{
    /// <summary>
    /// Gets the id of the tenant of the current request
    /// </summary>
    /// <param name="currentTenant">Ambient tenant</param>
    /// <returns>The tenant id</returns>
    public static Guid GetRequiredId(this ICurrentTenant currentTenant)
        => currentTenant.Id
            ?? throw new ForbiddenException("The request has no tenant.");
}
