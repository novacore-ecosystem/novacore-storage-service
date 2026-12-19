namespace NovaCore.Storage.Persistence.Configs;

public sealed class ResourceConfig : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> builder)
    {
        builder.ToTable("resources");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Category)
            .HasConversion(
                x => x.Value,
                x => ResourceCategory.Create(x))
            .HasMaxLength(ResourceCategory.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.FileName)
            .HasConversion(
                x => x.Value,
                x => FileName.Create(x))
            .HasMaxLength(FileName.MaxLength)
            .IsRequired();

        builder
            .Property(x => x.MimeType)
            .HasConversion(
                x => x.Value,
                x => MimeType.Create(x))
            .HasMaxLength(MimeType.MaxLength)
            .IsRequired();

        builder.HasIndex(x => new { x.TenantId, x.AppId });
        builder.HasIndex(x => new { x.TenantId, x.OwnerId });
        builder.HasIndex(x => new { x.TenantId, x.Type });

        builder.ConfigureCommonFields();
    }
}
