using MongoDB.Bson;
using MongoDB.Driver;

using NovaCore.Storage.Application.Abstractions.Messaging;
using NovaCore.Storage.Application.Abstractions.Usage;
using NovaCore.Storage.Application.Features.Usage.DTOs;
using NovaCore.Storage.Domain.Resources.Enums;

namespace NovaCore.Storage.Infrastructure.ReadModels;

/// <summary>
/// Usage summaries in MongoDB, rebuildable from the authoritative database
/// </summary>
/// <remarks>
/// Every document stores the last event sequence it applied, so replaying an event is a no-op
/// </remarks>
public sealed class MongoUsageProjection(
    IMongoDatabase database,
    TimeProvider timeProvider) : IUsageProjection, IUsageSummaryReadService
{
    private const string _tenantCollection = "tenant_usage_summaries";
    private const string _userCollection = "user_usage_summaries";
    private const string _typeCollection = "resource_type_usage_summaries";

    public async Task ApplyAsync(
        UsageDelta delta,
        long sequence,
        CancellationToken ct = default)
    {
        var tenant = delta.TenantId;
        var apps = delta.AppId is { } appId ? new Guid?[] { null, appId } : [null];

        foreach (var app in apps)
        {
            await IncAsync(_tenantCollection, Key(tenant, app), delta, sequence, ct);
            await IncAsync(_typeCollection, Key(tenant, app, "t", delta.ResourceType), delta, sequence, ct);
            if (delta.UserId is { } userId)
                await IncAsync(_userCollection, Key(tenant, app, "u", userId), delta, sequence, ct);
        }
    }

    public async Task<UsageOverviewDto> GetAsync(
        Guid tenantId,
        Guid? appId,
        Guid? userId,
        CancellationToken ct = default)
    {
        var summaryDoc = userId is { } user
            ? await FindAsync(_userCollection, Key(tenantId, appId, "u", user), ct)
            : await FindAsync(_tenantCollection, Key(tenantId, appId), ct);

        var byType = new List<UsageByTypeDto>();
        foreach (var type in Enum.GetValues<ResourceType>())
        {
            var typeDoc = await FindAsync(_typeCollection, Key(tenantId, appId, "t", type), ct);
            if (typeDoc is not null)
                byType.Add(new UsageByTypeDto(type, ToDto(typeDoc)));
        }

        return new UsageOverviewDto(
            summaryDoc is null ? Empty() : ToDto(summaryDoc),
            byType);
    }

    private async Task IncAsync(
        string collection,
        string id,
        UsageDelta delta,
        long sequence,
        CancellationToken ct)
    {
        var filter = Builders<BsonDocument>.Filter.And(
            Builders<BsonDocument>.Filter.Eq("_id", id),
            Builders<BsonDocument>.Filter.Lt("LastSequence", sequence));
        var update = Builders<BsonDocument>.Update
            .Inc("ResourceCount", (long)delta.ResourceCount)
            .Inc("OriginalBytes", delta.OriginalBytes)
            .Inc("VariantBytes", delta.VariantBytes)
            .Set("LastSequence", sequence)
            .Set("UpdatedAt", timeProvider.GetUtcNow().UtcDateTime);

        try
        {
            await database
                .GetCollection<BsonDocument>(collection)
                .UpdateOneAsync(
                    filter,
                    update,
                    new UpdateOptions { IsUpsert = true },
                    ct);
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            // The document already holds this or a later event
        }
    }

    private async Task<BsonDocument?> FindAsync(
        string collection,
        string id,
        CancellationToken ct)
    {
        var cursor = await database
            .GetCollection<BsonDocument>(collection)
            .FindAsync(Builders<BsonDocument>.Filter.Eq("_id", id), cancellationToken: ct);

        return await cursor.FirstOrDefaultAsync(ct);
    }

    private static string Key(
        Guid tenantId,
        Guid? appId,
        string? kind = null,
        object? subject = null) => string.Join(
            ':',
            new[]
            {
                tenantId.ToString("N"),
                appId?.ToString("N") ?? "all",
                kind,
                subject?.ToString(),
            }.Where(x => x is not null));

    private static UsageSummaryDto ToDto(BsonDocument doc)
    {
        var original = doc["OriginalBytes"].ToInt64();
        var variant = doc["VariantBytes"].ToInt64();

        return new UsageSummaryDto(
            doc["ResourceCount"].ToInt64(),
            original,
            variant,
            original + variant,
            doc["UpdatedAt"].ToUniversalTime());
    }

    private UsageSummaryDto Empty() => new(
        0,
        0,
        0,
        0,
        timeProvider.GetUtcNow().UtcDateTime);
}
