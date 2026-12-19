namespace NovaCore.Storage.Persistence.Configs;

public sealed class StorageQuotaConfigurationConfig : IEntityTypeConfiguration<StorageQuotaConfiguration>
{
    public void Configure(EntityTypeBuilder<StorageQuotaConfiguration> builder)
    {
        builder.ToTable("storage_quota_configurations");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasIndex(x => new { x.TenantId, x.AppId })
            .AreNullsDistinct(false)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
