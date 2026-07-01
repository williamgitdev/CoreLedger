using CoreLedger.Application.Abstractions;
using CoreLedger.Application.Common.Exceptions;
using CoreLedger.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoreLedger.Infrastructure.Repositories;

public sealed class UnitOfWork(CoreLedgerDbContext context) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException("Uma atualização concorrente foi detectada ao salvar as alterações.", ex);
        }
    }
}
