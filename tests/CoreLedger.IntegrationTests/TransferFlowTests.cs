using System.Net.Http.Json;
using FluentAssertions;
using CoreLedger.Application.Common.Dtos;

namespace CoreLedger.IntegrationTests;

public class TransferFlowTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task FullFlow_CreateDepositTransferAndCheckStatement_WorksEndToEnd()
    {
        var alice = await CreateAccountAsync("Alice", "BRL");
        var bob = await CreateAccountAsync("Bob", "BRL");

        await DepositAsync(alice.Id, 100m, "BRL");

        var transferResponse = await PostTransferAsync(
            new { FromAccountId = alice.Id, ToAccountId = bob.Id, Amount = 40m, Currency = "BRL" },
            Guid.NewGuid().ToString());

        transferResponse.EnsureSuccessStatusCode();
        var transferResult = await transferResponse.Content.ReadFromJsonAsync<TransferResultDto>();

        transferResult!.From.Balance.Should().Be(60m);
        transferResult.To.Balance.Should().Be(40m);

        var aliceBalance = await _client.GetFromJsonAsync<AccountDto>($"/accounts/{alice.Id}/balance");
        var bobBalance = await _client.GetFromJsonAsync<AccountDto>($"/accounts/{bob.Id}/balance");
        aliceBalance!.Balance.Should().Be(60m);
        bobBalance!.Balance.Should().Be(40m);

        var statement = await _client.GetFromJsonAsync<PagedResult<LedgerEntryDto>>(
            $"/accounts/{alice.Id}/statement?pageNumber=1&pageSize=10");
        statement!.Items.Should().ContainSingle(e => e.Direction == "Debit" && e.Amount == 40m);
    }

    [Fact]
    public async Task Transfer_RepeatedWithSameIdempotencyKey_DoesNotApplyTwice()
    {
        var alice = await CreateAccountAsync("Alice2", "BRL");
        var bob = await CreateAccountAsync("Bob2", "BRL");
        await DepositAsync(alice.Id, 100m, "BRL");

        var idempotencyKey = Guid.NewGuid().ToString();
        var payload = new { FromAccountId = alice.Id, ToAccountId = bob.Id, Amount = 25m, Currency = "BRL" };

        var first = await PostTransferAsync(payload, idempotencyKey);
        first.EnsureSuccessStatusCode();

        var second = await PostTransferAsync(payload, idempotencyKey);
        second.EnsureSuccessStatusCode();

        var aliceBalance = await _client.GetFromJsonAsync<AccountDto>($"/accounts/{alice.Id}/balance");
        aliceBalance!.Balance.Should().Be(75m);
    }

    private async Task<AccountDto> CreateAccountAsync(string owner, string currency)
    {
        var response = await _client.PostAsJsonAsync("/accounts", new { Owner = owner, Currency = currency });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AccountDto>())!;
    }

    private async Task DepositAsync(Guid accountId, decimal amount, string currency)
    {
        var response = await _client.PostAsJsonAsync($"/accounts/{accountId}/deposit", new { Amount = amount, Currency = currency });
        response.EnsureSuccessStatusCode();
    }

    private async Task<HttpResponseMessage> PostTransferAsync(object payload, string idempotencyKey)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/transfers")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Add("Idempotency-Key", idempotencyKey);

        return await _client.SendAsync(request);
    }
}
