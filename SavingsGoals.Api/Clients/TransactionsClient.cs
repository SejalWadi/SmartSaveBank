using System.Net.Http.Headers;
using SmartSave.Shared;

namespace SavingsGoals.Api.Clients;

public class TransactionsClient(HttpClient http, IConfiguration config)
{
    public async Task<string?> MoveAsync(int userId, string direction, decimal amount, string type, string note)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Post, "api/transactions/system")
            {
                Content = JsonContent.Create(new { userId, direction, amount, type, note })
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ServiceToken.Create(config, "SavingsGoals.Api"));
            var res = await http.SendAsync(req);
            return res.IsSuccessStatusCode ? null : await res.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException)
        {
            return "Transactions service is down. Try again later.";
        }
    }
}
