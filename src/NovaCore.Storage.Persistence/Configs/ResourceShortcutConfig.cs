namespace NovaCore.Storage.Persistence.Configs;

public sealed class ResourceShortcutConfig : IEntityTypeConfiguration<ResourceShortcut>
{
    public void Configure(EntityTypeBuilder<ResourceShortcut> builder)
    {
        builder.ToTable("resource_shortcuts");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .HasOne<Resource>()
            .WithMany()
            .HasForeignKey(x => x.ResourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(x => new { x.UserId, x.ResourceId, x.Kind })
            .IsUnique();
        builder.HasIndex(x => new { x.TenantId, x.UserId });

        builder.ConfigureCommonFields();
    }
}
