using NovaCore.Storage.Application.Features.Usage.DTOs;

namespace NovaCore.Storage.Application.Abstractions.Persistence.Usage;

public interface IQuotaService
{
    /// <summary>
    /// Predicts whether files fit; reserves nothing
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null for the whole tenant</param>
    /// <param name="fileSizes">Sizes of the files to add</param>
    /// <returns>The prediction</returns>
    Task<QuotaEvaluation> CheckAsync(
        Guid tenantId,
        Guid? appId,
        IReadOnlyCollection<long> fileSizes,
        CancellationToken ct = default);

    /// <summary>
    /// Holds capacity when files fit, under a lock that serializes concurrent callers
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id, or null</param>
    /// <param name="userId">User id</param>
    /// <param name="fileSizes">Sizes of the files to add</param>
    /// <returns>The prediction and, when allowed, the reservation id</returns>
    Task<QuotaReservationResult> TryReserveAsync(
        Guid tenantId,
        Guid? appId,
        Guid userId,
        IReadOnlyCollection<long> fileSizes,
        CancellationToken ct = default);

    /// <summary>
    /// Turns a reservation into usage
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="reservationId">Reservation id</param>
    Task CommitAsync(
        Guid tenantId,
        Guid reservationId,
        CancellationToken ct = default);

    /// <summary>
    /// Gives a reservation back
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="reservationId">Reservation id</param>
    Task ReleaseAsync(
        Guid tenantId,
        Guid reservationId,
        CancellationToken ct = default);
}
