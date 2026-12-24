using System.Linq.Expressions;

using Microsoft.EntityFrameworkCore.Query;

using NovaCore.BuildingBlock.MultiTenancy.Context;
using NovaCore.BuildingBlock.Persistence.Ef.DbContext;
using NovaCore.Storage.Persistence.Outbox;

namespace NovaCore.Storage.Persistence.Engine;

/// <summary>
/// Storage database shared by all tenants; rows of other tenants are filtered out of every query
/// </summary>
/// <remarks>
/// Code that works on an explicit tenant (quota, platform overview) opts out with IgnoreQueryFilters
/// </remarks>
public sealed class StorageDbContext(
    DbContextOptions<StorageDbContext> options,
    ICurrentTenant? currentTenant = null) : DbContextBase(options)
{
    /// <summary>Tenant of the current request; empty without one, so nothing matches</summary>
    public Guid CurrentTenantId => currentTenant?.Id ?? Guid.Empty;

    public DbSet<Resource> Resources { get; set; } = null!;
    public DbSet<ResourceVersion> ResourceVersions { get; set; } = null!;
    public DbSet<StorageObject> StorageObjects { get; set; } = null!;
    public DbSet<Folder> Folders { get; set; } = null!;
    public DbSet<FolderResource> FolderResources { get; set; } = null!;
    public DbSet<Tag> Tags { get; set; } = null!;
    public DbSet<ResourceTag> ResourceTags { get; set; } = null!;
    public DbSet<FolderTag> FolderTags { get; set; } = null!;
    public DbSet<ResourceShortcut> ResourceShortcuts { get; set; } = null!;
    public DbSet<UsageReservation> UsageReservations { get; set; } = null!;
    public DbSet<StorageQuotaConfiguration> QuotaConfigurations { get; set; } = null!;
    public DbSet<OutboxEvent> OutboxEvents { get; set; } = null!;

    protected override void ConfigureModel(ModelBuilder modelBuilder)
    {
        var tenantOwned = modelBuilder.Model
            .GetEntityTypes()
            .Where(x => x.FindProperty("TenantId")?.ClrType == typeof(Guid))
            .ToArray();
        foreach (var entityType in tenantOwned)
        {
            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var rowTenant = Expression.Call(
                typeof(EF),
                nameof(EF.Property),
                [typeof(Guid)],
                parameter,
                Expression.Constant("TenantId"));
            var current = Expression.Property(
                Expression.Constant(this),
                nameof(CurrentTenantId));
            Expression body = Expression.Equal(rowTenant, current);

            // EF takes one anonymous filter per type, so an existing one (soft delete) is merged
            var existing = entityType.GetDeclaredQueryFilters().FirstOrDefault()?.Expression;
            if (existing is not null)
            {
                var inherited = ReplacingExpressionVisitor.Replace(
                    existing.Parameters[0],
                    parameter,
                    existing.Body);
                body = Expression.AndAlso(inherited, body);
            }

            modelBuilder
                .Entity(entityType.ClrType)
                .HasQueryFilter(Expression.Lambda(body, parameter));
        }
    }
}
