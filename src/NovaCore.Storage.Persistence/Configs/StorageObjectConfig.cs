namespace NovaCore.Storage.Persistence.Configs;

public sealed class StorageObjectConfig : IEntityTypeConfiguration<StorageObject>
{
    public void Configure(EntityTypeBuilder<StorageObject> builder)
    {
        builder.ToTable("storage_objects");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.BucketName)
            .HasMaxLength(63)
            .IsRequired();

        builder
            .Property(x => x.ObjectKey)
            .HasMaxLength(1024)
            .IsRequired();

        builder
            .Property(x => x.ObjectVersion)
            .HasMaxLength(256);

        builder
            .Property(x => x.Variant)
            .HasMaxLength(64);

        builder
            .Property(x => x.Checksum)
            .HasMaxLength(128);

        builder
            .Property(x => x.ContentType)
            .HasConversion(
                x => x.Value,
                x => MimeType.Create(x))
            .HasMaxLength(MimeType.MaxLength)
            .IsRequired();

        builder
            .HasOne<Resource>()
            .WithMany()
            .HasForeignKey(x => x.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.ResourceId, x.VersionNo });
        builder
            .HasIndex(x => new { x.BucketName, x.ObjectKey })
            .IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.Status });

        builder.ConfigureCommonFields();
    }
}
