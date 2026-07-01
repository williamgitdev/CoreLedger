# CoreLedger

API de carteira digital / ledger financeiro construída em .NET 10, no estilo de uma conta corrente/Pix simplificado: criação de contas, depósitos, saques, transferências entre contas com **ledger de dupla entrada** e **idempotência**, consulta de saldo e extrato paginado.

Este projeto foi construído como peça de portfólio para demonstrar, em um domínio pequeno mas realista, práticas de arquitetura e engenharia usadas em times .NET sênior: Clean Architecture, DDD tático, CQRS, controle de concorrência, testes automatizados em múltiplas camadas, containerização e CI.

## Arquitetura

Clean Architecture / DDD tático, com a regra de dependência clássica: `Domain` não depende de nada; `Application` depende só de `Domain`; `Infrastructure` e `Api` dependem de `Application`/`Domain` (nunca o contrário).

```
CoreLedger/
├── src/
│   ├── CoreLedger.Domain/          # Entidades, Value Objects, regras de negócio puras
│   ├── CoreLedger.Application/     # CQRS (MediatR), validação, DTOs, interfaces de repositório
│   ├── CoreLedger.Infrastructure/  # EF Core, Npgsql, repositórios, migrations
│   └── CoreLedger.Api/             # Minimal APIs, DI, middleware, OpenAPI/Scalar
├── tests/
│   ├── CoreLedger.Domain.Tests/         # testes unitários puros do domínio
│   ├── CoreLedger.Application.Tests/    # testes unitários com repositórios mockados (NSubstitute)
│   └── CoreLedger.IntegrationTests/     # Testcontainers + Postgres real, via WebApplicationFactory
├── docker-compose.yml               # api + postgres
├── Dockerfile
└── .github/workflows/ci.yml         # restore/build/test no push e PR
```

## Decisões técnicas

- **CQRS com MediatR**: separa comandos (mutam estado) de queries (leitura).
- **Value Object `Money`** (Amount + Currency): imutável, valida moeda e valores, com operadores sobrecarregados, evitando usar `decimal` solto para representar dinheiro.
- **Ledger de dupla entrada**: toda transferência gera duas `LedgerEntry` (débito + crédito) que somam zero, o modelo usado por sistemas financeiros reais.
- **Idempotência via header `Idempotency-Key`**: a tabela `idempotency_keys` guarda a resposta da primeira execução de uma transferência; reenviar a mesma chave retorna o resultado original em vez de duplicar a operação: um problema clássico em sistemas de pagamento.
- **Concorrência otimista via `xmin`**: para o Postgres, o token de concorrência usa a coluna de sistema `xmin` (idiomático do Npgsql) em vez de uma coluna rowversion gerenciada manualmente. O handler de transferência recarrega e tenta novamente (até 3 vezes) se detectar uma atualização concorrente.
- **Ordenação consistente de contas**: ao carregar o par de contas de uma transferência, elas são sempre buscadas em ordem ascendente de Id, para que o `SaveChanges` emita as atualizações na mesma ordem em ambas as pontas, evitando deadlocks entre transferências concorrentes no sentido oposto.
- **FluentValidation**: validação de entrada desacoplada dos handlers, com mensagens em português.
- **Tratamento global de exceções → ProblemDetails**: respostas de erro padronizadas (RFC 7807), com mapeamento de exceções de domínio para os códigos HTTP apropriados.
- **Serilog**: logging estruturado no console.
- **Health check (`/health`) + rate limiting nativo do ASP.NET Core**: preocupações básicas de prontidão para produção.
- **Testcontainers** nos testes de integração: sobe um Postgres real via Docker, em vez de um banco em memória.
- **Migrations aplicadas automaticamente no startup da API**: conveniência para rodar localmente com um único comando (`docker compose up`); em produção isso normalmente seria uma etapa separada do pipeline de deploy.

## Stack

.NET 10 · ASP.NET Core Minimal APIs · PostgreSQL + Npgsql/EF Core 10 · MediatR · FluentValidation · Serilog · xUnit + FluentAssertions + NSubstitute · Testcontainers.PostgreSql · Microsoft.AspNetCore.OpenApi + Scalar · Docker / docker-compose

## Como rodar

### Com Docker (recomendado)

```bash
docker compose up
```

A API sobe em `http://localhost:8080`, com o Postgres já configurado e as migrations aplicadas automaticamente. Em ambiente de desenvolvimento, a documentação interativa (Scalar) fica em `http://localhost:8080/scalar/v1`.

### Localmente (sem Docker para a API)

Requer um Postgres acessível na connection string configurada em `src/CoreLedger.Api/appsettings.json` (`ConnectionStrings:Postgres`).

```bash
dotnet run --project src/CoreLedger.Api
```

## Endpoints principais

| Método | Rota                              | Descrição                          |
|--------|-----------------------------------|-------------------------------------|
| POST   | `/accounts`                       | Cria uma conta                      |
| POST   | `/accounts/{id}/deposit`          | Deposita na conta                   |
| POST   | `/accounts/{id}/withdraw`         | Saca da conta                       |
| POST   | `/transfers`                      | Transfere entre duas contas (requer header `Idempotency-Key`) |
| GET    | `/accounts/{id}/balance`          | Consulta o saldo                    |
| GET    | `/accounts/{id}/statement`        | Consulta o extrato paginado         |
| GET    | `/health`                         | Health check                        |

## Como testar

```bash
dotnet test
```

Os testes de `CoreLedger.Domain.Tests` e `CoreLedger.Application.Tests` não precisam de nenhuma infraestrutura externa. Os testes de `CoreLedger.IntegrationTests` usam Testcontainers e **precisam do Docker rodando** localmente, pois sobem um Postgres real e exercitam o fluxo completo (criar contas → depositar → transferir → conferir extrato), incluindo um teste que confirma que repetir uma transferência com o mesmo `Idempotency-Key` não duplica o efeito.

## Roadmap / Próximos passos

Fora de escopo deliberadamente nesta primeira versão:

- **Deploy em nuvem** (Azure/Fly.io/Railway): próximo passo natural após validar o projeto localmente e no CI.
- **Autenticação/autorização (JWT)**: o foco inicial foi nas regras de negócio financeiras (ledger, idempotência, concorrência), que são o diferencial técnico do projeto.

## Nota sobre dependências

O pacote `Microsoft.AspNetCore.OpenApi` 10.0.9 traz transitivamente `Microsoft.OpenApi` 2.0.0, que tem um aviso de vulnerabilidade conhecida (NU1903). Ainda não há uma versão mais recente do `Microsoft.AspNetCore.OpenApi` disponível que resolva isso; vale revisitar quando a Microsoft publicar uma atualização.

## Suporte

Duvidas ou sugestoes? Abra uma issue no repositorio.

## Licenca

Projeto pessoal para fins de portfolio.
