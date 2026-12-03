using FinanceSystem.Domain.Contract;

namespace FinanceSystem.Persistence.Mappings;

public class DomainEventModelMap : IEntityTypeConfiguration<DomainEventModel>
{
    public void Configure(EntityTypeBuilder<DomainEventModel> builder)
    {
        builder.ToTable("DomainEvents");

        builder.HasKey(e => e.EventId);

        builder
            .Property(e => e.EventId)
            .HasColumnName("EventId")
            .ValueGeneratedNever();

        builder
            .Property(e => e.HappenDateTime)
            .IsRequired()
            .HasColumnName("HappenDateTime");

        builder
            .Property(e => e.LockedUntil)
            .HasColumnName("LockedUntil");

        builder
            .Property(e => e.DispatchState)
            .IsRequired()
            .HasColumnName("DispatchState");

        builder
            .Property(e => e.DispatchedAtUtc)
            .HasColumnName("DispatchedAtUtc");

        builder
            .Property(e => e.EntityName)
            .IsRequired()
            .HasColumnName("EntityName");

        builder
            .Property(e => e.EventType)
            .IsRequired()
            .HasColumnName("EventType");

        builder
            .Property(e => e.EventBody)
            .IsRequired()
            .HasColumnName("EventBody");

        builder
            .Property(e => e.RetryCount)
            .IsRequired()
            .HasColumnName("RetryCount");

        builder
            .Property(e => e.NextRetryAt)
            .HasColumnName("NextRetryAt");

        builder
            .HasIndex(e => e.HappenDateTime)
            .HasDatabaseName("IX_DomainEvents_HappenDateTime");
    }
}
