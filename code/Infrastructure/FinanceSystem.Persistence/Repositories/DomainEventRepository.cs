using FinanceSystem.Domain.Contract;

namespace FinanceSystem.Persistence.Repositories;

public class DomainEventRepository(IDbContext context) : IDomainEventRepository
{
    private readonly DbSet<DomainEventModel> _domainEvents = context.DbSet<DomainEventModel>();

    public async Task AddAsync(DomainEventModel entity, CancellationToken cancellationToken)
    {
        await _domainEvents.AddAsync(entity, cancellationToken);
    }

    public async Task<List<DomainEventModel>> GetPendingAsync(int batchSize, TimeSpan lockDuration, CancellationToken cancellationToken)
    {
        const int inProgress = (int)DispatchState.InProgress;
        const int pending = (int)DispatchState.Pending;

        return await _domainEvents
            .FromSql($"""
                      UPDATE "DomainEvents"
                      SET "DispatchState" = {inProgress},
                          "LockedUntil" = now() + {lockDuration}
                      WHERE "EventId" IN (
                          SELECT "EventId"
                          FROM "DomainEvents"
                          WHERE "DispatchState" = {pending}
                                OR ("DispatchState" = {inProgress} AND "LockedUntil" < now())
                          ORDER BY "HappenDateTime"
                          LIMIT {batchSize}
                          FOR UPDATE SKIP LOCKED
                      )
                      RETURNING *
                      """)
            .IgnoreQueryFilters()
            .ToListAsync(cancellationToken);
    }
}
