namespace CoreLedger.Application.Abstractions;

public interface IUnitOfWork
{
    /// <summary>
    /// Persiste as alterações pendentes. Lança <see cref="Common.Exceptions.ConcurrencyConflictException"/>
    /// se uma violação de concorrência otimista for detectada (traduzida a partir do provedor de persistência).
    /// </summary>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
