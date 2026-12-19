namespace NovaCore.Storage.Persistence.Configs;

public sealed class FolderResourceConfig : IEntityTypeConfiguration<FolderResource>
{
    public void Configure(EntityTypeBuilder<FolderResource> builder)
    {
        builder.ToTable("folder_resources");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasOne<Folder>()
            .WithMany()
            .HasForeignKey(x => x.FolderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne<Resource>()
            .WithMany()
            .HasForeignKey(x => x.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.FolderId, x.ResourceId })
            .IsUnique();
        builder.HasIndex(x => x.ResourceId);

        builder.ConfigureCommonFields();
    }
}
