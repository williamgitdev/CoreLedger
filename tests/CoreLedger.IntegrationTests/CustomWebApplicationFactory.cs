using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Testcontainers.PostgreSql;

namespace CoreLedger.IntegrationTests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("coreledger_tests")
        .WithUsername("coreledger")
        .WithPassword("coreledger")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            configBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = _postgres.GetConnectionString()
            });
        });
    }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        // Program.cs lê a connection string direto de builder.Configuration antes do Build(),
        // ou seja, antes do ConfigureAppConfiguration acima ter efeito. Variável de ambiente
        // já está presente desde a primeira leitura, então é o único jeito confiável de
        // sobrescrever esse valor para o host de teste.
        Environment.SetEnvironmentVariable("ConnectionStrings__Postgres", _postgres.GetConnectionString());

        // Força a construção do host agora (em vez de na primeira requisição HTTP), já que
        // o próprio Program.cs aplica as migrations automaticamente ao iniciar.
        _ = Server;
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await base.DisposeAsync();
    }
}
