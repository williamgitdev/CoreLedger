using CoreLedger.Application.Abstractions;
using CoreLedger.Domain.Idempotency;
using CoreLedger.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoreLedger.Infrastructure.Repositories;

public sealed class IdempotencyStore(CoreLedgerDbContext context) : IIdempotencyStore
{
    public Task<IdempotencyKey?> FindAsync(string key, CancellationToken cancellationToken) =>
        context.IdempotencyKeys.AsNoTracking().FirstOrDefaultAsync(k => k.Key == key, cancellationToken);

    public void Save(IdempotencyKey idempotencyKey) => context.IdempotencyKeys.Add(idempotencyKey);
}
