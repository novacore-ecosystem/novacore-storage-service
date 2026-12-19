using NovaCore.BuildingBlock.Persistence.Ef.DbContext;
using NovaCore.Storage.Persistence.Outbox;

namespace NovaCore.Storage.Persistence.Engine;

public sealed class StorageDbContext(DbContextOptions<StorageDbContext> options)
    : DbContextBase(options)
{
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
}
