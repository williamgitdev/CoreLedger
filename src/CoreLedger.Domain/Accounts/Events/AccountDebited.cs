using CoreLedger.Domain.Common;

namespace CoreLedger.Domain.Accounts.Events;

public sealed record AccountDebited(Guid AccountId, Money Amount, DateTime OccurredOnUtc) : IDomainEvent;
