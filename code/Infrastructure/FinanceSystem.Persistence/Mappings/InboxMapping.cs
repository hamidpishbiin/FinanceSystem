using Shared.Core.Messaging;

namespace FinanceSystem.Persistence.Mappings;

public class InboxMapping : IEntityTypeConfiguration<Inbox>
{
    public void Configure(EntityTypeBuilder<Inbox> builder)
    {
        builder.ToTable("Inbox");

        builder.HasKey(p => new { p.EventId, p.ConsumerName });
    }
}
