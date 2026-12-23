using Shared.Core.Messaging;

namespace FinanceSystem.Persistence.Repositories;

public class InboxRepository(IDbContext context) : IInboxRepository
{
    private readonly DbSet<Inbox> _dbSet = context.DbSet<Inbox>();

    public void Add(Inbox entity)
    {
        _dbSet.Add(entity);
    }
}
