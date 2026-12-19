using System.Security.Claims;

using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Storage.Application.Abstractions.Security;

namespace NovaCore.Storage.API.Security;

/// <summary>
/// Reads the caller from the verified token of the current request
/// </summary>
/// <remarks>
/// The tenant always comes from the token claim; a tenant sent in a body, query or header is never used
/// </remarks>
public sealed class HttpCallerContext(IHttpContextAccessor accessor) : ICallerContext
{
    public Guid TenantId
    {
        get
        {
            var value = Principal.FindFirst(AppClaimTypes.TenantId)?.Value;
            var isValid = Guid.TryParse(value, out var tenantId) && tenantId != Guid.Empty;

            return isValid
                ? tenantId
                : throw new ForbiddenException("The token carries no tenant.");
        }
    }

    public Guid? UserId
    {
        get
        {
            var value = Principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Guid.TryParse(value, out var userId) ? userId : null;
        }
    }

    public bool IsService => ServiceName is not null;

    public string? ServiceName => Principal.FindFirst(StorageClaimTypes.ServiceName)?.Value;

    public bool HasPermission(string permission) => Principal
        .FindAll(AppClaimTypes.Permission)
        .Any(claim => claim.Value == permission);

    private ClaimsPrincipal Principal => accessor.HttpContext?.User
        ?? throw new InvalidOperationException("There is no active request.");
}
