using NovaCore.Storage.Persistence.Outbox;

namespace NovaCore.Storage.Persistence.Configs;

public sealed class OutboxEventConfig : IEntityTypeConfiguration<OutboxEvent>
{
    public void Configure(EntityTypeBuilder<OutboxEvent> builder)
    {
        builder.ToTable("outbox_events");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder
            .Property(x => x.Sequence)
            .UseIdentityByDefaultColumn()
            .ValueGeneratedOnAdd();

        builder
            .Property(x => x.Type)
            .HasMaxLength(100)
            .IsRequired();

        builder
            .Property(x => x.Payload)
            .HasColumnType("jsonb")
            .IsRequired();

        builder
            .Property(x => x.LastError)
            .HasMaxLength(2000);

        builder
            .HasIndex(x => x.Sequence)
            .IsUnique();
        builder.HasIndex(x => new { x.ProcessedAt, x.Sequence });

        builder.ConfigureCommonFields();
    }
}
