namespace CoreLedger.Application.Common.Exceptions;

public sealed class NotFoundException(string entityName, object key)
    : Exception($"{entityName} com id '{key}' não foi encontrado(a).");
