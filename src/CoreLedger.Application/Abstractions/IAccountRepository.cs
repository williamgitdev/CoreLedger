using CoreLedger.Domain.Accounts;
using CoreLedger.Domain.Ledger;

namespace CoreLedger.Application.Abstractions;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Carrega as duas contas ordenadas por Id ascendente, para que quaisquer transferências
    /// concorrentes entre o mesmo par de contas sempre adquiram locks na mesma ordem (evita deadlocks).
    /// </summary>
    Task<(Account? Left, Account? Right)> GetOrderedPairAsync(Guid accountId1, Guid accountId2, CancellationToken cancellationToken);

    void Add(Account account);

    void AddLedgerEntries(IEnumerable<LedgerEntry> entries);

    Task<IReadOnlyList<LedgerEntry>> GetStatementPageAsync(Guid accountId, int pageNumber, int pageSize, CancellationToken cancellationToken);

    Task<int> GetStatementCountAsync(Guid accountId, CancellationToken cancellationToken);
}
