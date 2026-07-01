using CoreLedger.Domain.Accounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoreLedger.Infrastructure.Persistence.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Owner).HasMaxLength(200).IsRequired();
        builder.Property(a => a.CreatedAtUtc).IsRequired();

        builder.OwnsOne(a => a.Balance, money =>
        {
            money.Property(m => m.Amount).HasColumnName("balance_amount").HasPrecision(18, 2).IsRequired();
            money.Property(m => m.Currency).HasColumnName("balance_currency").HasMaxLength(3).IsRequired();
        });

        // Idioma do Npgsql para concorrência otimista: a coluna de sistema `xmin` do Postgres
        // muda a cada atualização de linha, servindo como token de concorrência sem precisar
        // de uma coluna rowversion gerenciada pela aplicação.
        builder.Property<uint>("xmin").IsRowVersion().HasColumnName("xmin");
    }
}
