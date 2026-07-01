using CoreLedger.Application.Accounts.Commands.CreateAccount;
using CoreLedger.Application.Accounts.Commands.Deposit;
using CoreLedger.Application.Accounts.Commands.Transfer;
using CoreLedger.Application.Accounts.Commands.Withdraw;
using CoreLedger.Application.Accounts.Queries.GetBalance;
using CoreLedger.Application.Accounts.Queries.GetStatement;
using CoreLedger.Api.Contracts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CoreLedger.Api.Endpoints;

public static class AccountEndpoints
{
    public static IEndpointRouteBuilder MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        var accounts = app.MapGroup("/accounts").WithTags("Accounts");

        accounts.MapPost("/", async (CreateAccountRequest request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new CreateAccountCommand(request.Owner, request.Currency), ct);
            return Results.Created($"/accounts/{result.Id}", result);
        })
        .WithSummary("Cria uma nova conta")
        .WithDescription("Abre uma conta (carteira) com saldo inicial zero na moeda informada.");

        accounts.MapPost("/{id:guid}/deposit", async (Guid id, DepositRequest request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new DepositCommand(id, request.Amount, request.Currency), ct);
            return Results.Ok(result);
        })
        .WithSummary("Deposita em uma conta")
        .WithDescription("Credita o valor informado na conta e retorna o saldo atualizado.");

        accounts.MapPost("/{id:guid}/withdraw", async (Guid id, WithdrawRequest request, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new WithdrawCommand(id, request.Amount, request.Currency), ct);
            return Results.Ok(result);
        })
        .WithSummary("Saca de uma conta")
        .WithDescription("Debita o valor informado da conta, rejeitando o saque se o saldo for insuficiente.");

        accounts.MapGet("/{id:guid}/balance", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetBalanceQuery(id), ct);
            return Results.Ok(result);
        })
        .WithSummary("Consulta o saldo de uma conta");

        accounts.MapGet("/{id:guid}/statement", async (
            Guid id,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ISender sender,
            CancellationToken ct) =>
        {
            var query = new GetStatementQuery(id, pageNumber == 0 ? 1 : pageNumber, pageSize == 0 ? 20 : pageSize);
            var result = await sender.Send(query, ct);
            return Results.Ok(result);
        })
        .WithSummary("Consulta o extrato paginado de uma conta");

        app.MapPost("/transfers", async (
            TransferRequest request,
            [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
            ISender sender,
            CancellationToken ct) =>
        {
            var command = new TransferCommand(
                request.FromAccountId, request.ToAccountId, request.Amount, request.Currency, idempotencyKey);
            var result = await sender.Send(command, ct);
            return Results.Ok(result);
        })
        .WithTags("Transfers")
        .WithSummary("Transfere valores entre duas contas")
        .WithDescription("Requer o cabeçalho Idempotency-Key; reenviar a mesma chave retorna o resultado original sem duplicar a transferência.");

        return app;
    }
}
