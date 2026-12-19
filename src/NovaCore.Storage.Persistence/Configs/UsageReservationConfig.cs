namespace NovaCore.Storage.Persistence.Configs;

public sealed class UsageReservationConfig : IEntityTypeConfiguration<UsageReservation>
{
    public void Configure(EntityTypeBuilder<UsageReservation> builder)
    {
        builder.ToTable("usage_reservations");

        builder.HasKey(x => x.Id);

        builder
            .Property(x => x.Id)
            .ValueGeneratedNever();

        builder.HasIndex(x => new { x.TenantId, x.Status, x.ExpiresAt });

        builder.ConfigureCommonFields();
    }
}
