using Shared.Domain;

namespace FinanceSystem.Domain.Contract;

public interface IDomainEventRepository : IRepository
{
    Task AddAsync(DomainEventModel entity, CancellationToken cancellationToken);
    Task<List<DomainEventModel>> GetPendingAsync(int batchSize, TimeSpan lockDuration, CancellationToken cancellationToken);
}
