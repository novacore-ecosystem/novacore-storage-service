using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Storage.Application.Abstractions.Persistence.Usage;
using NovaCore.Storage.Application.Configuration;
using NovaCore.Storage.Application.Features.Usage.DTOs;
using NovaCore.Storage.Domain.Storage.Enums;
using NovaCore.Storage.Domain.Usage.Enums;

namespace NovaCore.Storage.Persistence.Contexts.Usage;

public sealed class QuotaService(
    StorageDbContext context,
    IOptions<StorageLimitsOptions> limits,
    TimeProvider timeProvider) : IQuotaService, IPersistenceService
{
    public async Task<QuotaEvaluation> CheckAsync(
        Guid tenantId,
        Guid? appId,
        IReadOnlyCollection<long> fileSizes,
        CancellationToken ct = default)
    {
        var evaluation = await EvaluateAsync(
            tenantId,
            appId,
            fileSizes,
            ct);

        return evaluation;
    }

    public async Task<QuotaReservationResult> TryReserveAsync(
        Guid tenantId,
        Guid? appId,
        Guid userId,
        IReadOnlyCollection<long> fileSizes,
        CancellationToken ct = default)
    {
        // A user transaction must run inside the retry strategy of the provider
        var strategy = context.Database.CreateExecutionStrategy();
        var result = await strategy.ExecuteAsync(
            token => ReserveAsync(
                tenantId,
                appId,
                userId,
                fileSizes,
                token),
            ct);

        return result;
    }

    private async Task<QuotaReservationResult> ReserveAsync(
        Guid tenantId,
        Guid? appId,
        Guid userId,
        IReadOnlyCollection<long> fileSizes,
        CancellationToken ct)
    {
        context.ChangeTracker.Clear();
        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        // One tenant at a time, so two uploads cannot both pass the same check
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({tenantId.ToString()}, 0))",
            ct);

        var evaluation = await EvaluateAsync(
            tenantId,
            appId,
            fileSizes,
            ct);
        if (!evaluation.Allowed)
        {
            await transaction.RollbackAsync(ct);

            return new QuotaReservationResult(evaluation, null);
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var reservation = UsageReservation.Create(
            tenantId,
            appId,
            userId,
            fileSizes.Sum(),
            fileSizes.Count,
            now.AddMinutes(limits.Value.ReservationMinutes));
        await context.UsageReservations.AddAsync(reservation, ct);
        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return new QuotaReservationResult(evaluation, reservation.Id);
    }

    public async Task CommitAsync(
        Guid tenantId,
        Guid reservationId,
        CancellationToken ct = default)
    {
        var reservation = await FindReservationAsync(
            tenantId,
            reservationId,
            ct);

        reservation.Commit(timeProvider.GetUtcNow().UtcDateTime);
        await context.SaveChangesAsync(ct);
    }

    public async Task ReleaseAsync(
        Guid tenantId,
        Guid reservationId,
        CancellationToken ct = default)
    {
        var reservation = await FindReservationAsync(
            tenantId,
            reservationId,
            ct);

        reservation.Release();
        await context.SaveChangesAsync(ct);
    }

    private async Task<UsageReservation> FindReservationAsync(
        Guid tenantId,
        Guid reservationId,
        CancellationToken ct)
    {
        var reservation = await context.UsageReservations.IgnoreQueryFilters().FirstOrDefaultAsync(
            x => x.TenantId == tenantId && x.Id == reservationId,
            ct)
            ?? throw new NotFoundException(nameof(UsageReservation), reservationId);

        return reservation;
    }

    private async Task<QuotaEvaluation> EvaluateAsync(
        Guid tenantId,
        Guid? appId,
        IReadOnlyCollection<long> fileSizes,
        CancellationToken ct)
    {
        // Tenant limit always applies; an app limit narrows it further
        var tenantEvaluation = await EvaluateScopeAsync(
            tenantId,
            null,
            fileSizes,
            ct);
        if (appId is null) return tenantEvaluation;

        var hasAppLimit = await context.QuotaConfigurations.IgnoreQueryFilters().AnyAsync(
            x => x.TenantId == tenantId && x.AppId == appId,
            ct);
        if (!hasAppLimit) return tenantEvaluation;

        var appEvaluation = await EvaluateScopeAsync(
            tenantId,
            appId,
            fileSizes,
            ct);

        return appEvaluation.Allowed ? tenantEvaluation : appEvaluation;
    }

    private async Task<QuotaEvaluation> EvaluateScopeAsync(
        Guid tenantId,
        Guid? appId,
        IReadOnlyCollection<long> fileSizes,
        CancellationToken ct)
    {
        var configuration = await context.QuotaConfigurations
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TenantId == tenantId && x.AppId == appId,
                ct)
            ?? StorageQuotaConfiguration.Create(
                tenantId,
                appId,
                limits.Value.DefaultQuotaBytes,
                limits.Value.DefaultMaxFileSizeBytes);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var objects = context.StorageObjects
            .IgnoreQueryFilters()
            .Where(x => x.TenantId == tenantId && x.Status == StorageObjectStatus.Stored);
        var reservations = context.UsageReservations
            .IgnoreQueryFilters()
            .Where(x => x.TenantId == tenantId
                && x.Status == ReservationStatus.Reserved
                && x.ExpiresAt > now);
        if (appId is not null)
        {
            objects = objects.Where(x => context.Resources.IgnoreQueryFilters().Any(r => r.Id == x.ResourceId && r.AppId == appId));
            reservations = reservations.Where(x => x.AppId == appId);
        }

        var stored = await objects.SumAsync(x => (long?)x.Size, ct) ?? 0;
        var held = await reservations.SumAsync(x => (long?)x.Bytes, ct) ?? 0;

        return configuration.Evaluate(stored + held, fileSizes);
    }
}
