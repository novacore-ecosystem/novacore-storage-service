namespace NovaCore.Storage.Persistence.Configs;

public sealed class FolderConfig : IEntityTypeConfiguration<Folder>
{
    public void Configure(EntityTypeBuilder<Folder> builder)
    {
        builder.ToTable("folders");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasConversion(
                x => x.Value,
                x => FolderName.Create(x))
            .HasMaxLength(FolderName.MaxLength)
            .IsRequired();

        builder
            .HasOne<Folder>()
            .WithMany()
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.AppId });
        builder.HasIndex(x => new { x.TenantId, x.ParentId });

        builder.ConfigureCommonFields();
    }
}
