using System.Net.Http.Headers;
using System.Net.Http.Json;
using SmartSave.Shared;

namespace Transactions.Api.Clients;

public record AccountDto(int UserId, string AccountNumber, string HolderName, decimal Balance);

public class AccountsClient(HttpClient http, IConfiguration config)
{
    public Task<AccountDto?> GetByUserAsync(int userId) => GetAsync($"api/accounts/by-user/{userId}");
    public Task<AccountDto?> GetByNumberAsync(string number) => GetAsync($"api/accounts/by-number/{number}");

    public async Task<(AccountDto? account, string? error)> MoveAsync(string number, string direction, decimal amount)
    {
        try
        {
            var res = await http.SendAsync(Request(HttpMethod.Post, $"api/accounts/{number}/{direction}", new { amount }));
            if (!res.IsSuccessStatusCode)
                return (null, await res.Content.ReadAsStringAsync());
            return (await res.Content.ReadFromJsonAsync<AccountDto>(), null);
        }
        catch (HttpRequestException)
        {
            return (null, "Accounts service is down. Try again later.");
        }
    }

    private async Task<AccountDto?> GetAsync(string url)
    {
        var res = await http.SendAsync(Request(HttpMethod.Get, url));
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<AccountDto>() : null;
    }

    private HttpRequestMessage Request(HttpMethod method, string url, object? body = null)
    {
        var req = new HttpRequestMessage(method, url);
        if (body is not null) req.Content = JsonContent.Create(body);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ServiceToken.Create(config, "Transactions.Api"));
        return req;
    }
}
