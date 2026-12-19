namespace NovaCore.Storage.Persistence.Configs;

public sealed class ResourceVersionConfig : IEntityTypeConfiguration<ResourceVersion>
{
    public void Configure(EntityTypeBuilder<ResourceVersion> builder)
    {
        builder.ToTable("resource_versions");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.MimeType)
            .HasConversion(
                x => x.Value,
                x => MimeType.Create(x))
            .HasMaxLength(MimeType.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.Checksum)
            .HasMaxLength(128);

        builder
            .HasOne<Resource>()
            .WithMany()
            .HasForeignKey(x => x.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.ResourceId, x.VersionNo })
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
