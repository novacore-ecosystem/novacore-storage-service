namespace NovaCore.Storage.Application.Features.Usage.DTOs;

public sealed record QuotaReservationResult(
    QuotaEvaluation Evaluation,
    Guid? ReservationId);

