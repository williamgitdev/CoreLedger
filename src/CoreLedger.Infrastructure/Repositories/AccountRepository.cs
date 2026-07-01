using CoreLedger.Application.Abstractions;
using CoreLedger.Domain.Accounts;
using CoreLedger.Domain.Ledger;
using CoreLedger.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoreLedger.Infrastructure.Repositories;

public sealed class AccountRepository(CoreLedgerDbContext context) : IAccountRepository
{
    public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        context.Accounts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<(Account? Left, Account? Right)> GetOrderedPairAsync(
        Guid accountId1, Guid accountId2, CancellationToken cancellationToken)
    {
        // Consultar (e assim anexar ao change tracker) em ordem ascendente de Id garante que o
        // SaveChanges emita os UPDATEs nessa mesma ordem consistente para os dois lados da
        // transferência, evitando deadlocks entre transferências concorrentes que tocam o
        // mesmo par de contas em direções opostas.
        var orderedIds = accountId1 < accountId2
            ? (First: accountId1, Second: accountId2)
            : (First: accountId2, Second: accountId1);

        var found = await context.Accounts
            .Where(a => a.Id == orderedIds.First || a.Id == orderedIds.Second)
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken);

        var left = found.FirstOrDefault(a => a.Id == orderedIds.First);
        var right = found.FirstOrDefault(a => a.Id == orderedIds.Second);
        return (left, right);
    }

    public void Add(Account account) => context.Accounts.Add(account);

    public void AddLedgerEntries(IEnumerable<LedgerEntry> entries) => context.LedgerEntries.AddRange(entries);

    public async Task<IReadOnlyList<LedgerEntry>> GetStatementPageAsync(
        Guid accountId, int pageNumber, int pageSize, CancellationToken cancellationToken) =>
        await context.LedgerEntries
            .Where(e => e.AccountId == accountId)
            .OrderByDescending(e => e.CreatedAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public Task<int> GetStatementCountAsync(Guid accountId, CancellationToken cancellationToken) =>
        context.LedgerEntries.CountAsync(e => e.AccountId == accountId, cancellationToken);
}
