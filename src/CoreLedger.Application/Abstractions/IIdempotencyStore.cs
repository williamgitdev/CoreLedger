using CoreLedger.Domain.Idempotency;

namespace CoreLedger.Application.Abstractions;

public interface IIdempotencyStore
{
    Task<IdempotencyKey?> FindAsync(string key, CancellationToken cancellationToken);

    void Save(IdempotencyKey idempotencyKey);
}
