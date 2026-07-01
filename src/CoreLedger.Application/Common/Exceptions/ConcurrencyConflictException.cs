namespace CoreLedger.Application.Common.Exceptions;

/// <summary>Lançada quando uma verificação de concorrência otimista falha ao persistir alterações.</summary>
public sealed class ConcurrencyConflictException(string message, Exception? innerException = null)
    : Exception(message, innerException);
