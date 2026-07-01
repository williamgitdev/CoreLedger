using CoreLedger.Domain.Common;

namespace CoreLedger.Domain.Accounts.Events;

public sealed record AccountCredited(Guid AccountId, Money Amount, DateTime OccurredOnUtc) : IDomainEvent;
