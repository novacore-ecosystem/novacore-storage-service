namespace NovaCore.Storage.Persistence.Configs;

public sealed class FolderTagConfig : IEntityTypeConfiguration<FolderTag>
{
    public void Configure(EntityTypeBuilder<FolderTag> builder)
    {
        builder.ToTable("folder_tags");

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
            .HasOne<Tag>()
            .WithMany()
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.FolderId, x.TagId })
            .IsUnique();
        builder.HasIndex(x => x.TagId);

        builder.ConfigureCommonFields();
    }
}
