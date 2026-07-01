using CoreLedger.Domain.Accounts;
using CoreLedger.Domain.Idempotency;
using CoreLedger.Domain.Ledger;
using Microsoft.EntityFrameworkCore;

namespace CoreLedger.Infrastructure.Persistence;

public sealed class CoreLedgerDbContext(DbContextOptions<CoreLedgerDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoreLedgerDbContext).Assembly);
    }
}
