namespace CoreLedger.Domain.Idempotency;

/// <summary>
/// Guarda o resultado da primeira execução de uma requisição marcada com o cabeçalho Idempotency-Key,
/// para que repetições retornem a resposta original em vez de reaplicar a operação.
/// </summary>
public sealed class IdempotencyKey
{
    public string Key { get; private set; } = null!;
    public string RequestPath { get; private set; } = null!;
    public int ResponseStatusCode { get; private set; }
    public string ResponseBody { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    private IdempotencyKey() { }

    public IdempotencyKey(string key, string requestPath, int responseStatusCode, string responseBody)
    {
        Key = key;
        RequestPath = requestPath;
        ResponseStatusCode = responseStatusCode;
        ResponseBody = responseBody;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
