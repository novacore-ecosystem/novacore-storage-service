namespace NovaCore.Storage.Persistence.Configs;

public sealed class TagConfig : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("tags");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Name)
            .HasConversion(
                x => x.Value,
                x => TagName.Create(x))
            .HasMaxLength(TagName.MaxLength)
            .IsRequired();

        builder
            .HasIndex(x => new { x.TenantId, x.AppId, x.Name })
            .AreNullsDistinct(false)
            .IsUnique();

        builder.ConfigureCommonFields();
    }
}
