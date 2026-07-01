using CoreLedger.Domain.Idempotency;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoreLedger.Infrastructure.Persistence.Configurations;

public sealed class IdempotencyKeyConfiguration : IEntityTypeConfiguration<IdempotencyKey>
{
    public void Configure(EntityTypeBuilder<IdempotencyKey> builder)
    {
        builder.ToTable("idempotency_keys");
        builder.HasKey(k => k.Key);

        builder.Property(k => k.Key).HasMaxLength(200);
        builder.Property(k => k.RequestPath).HasMaxLength(200).IsRequired();
        builder.Property(k => k.ResponseStatusCode).IsRequired();
        builder.Property(k => k.ResponseBody).IsRequired();
        builder.Property(k => k.CreatedAtUtc).IsRequired();
    }
}
