using System.Net.Http.Headers;
using SmartSave.Shared;

namespace Transactions.Api.Clients;

public class NotificationsClient(HttpClient http, IConfiguration config, ILogger<NotificationsClient> log)
{
    public async Task SendAsync(int userId, string message)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Post, "api/notifications")
            {
                Content = JsonContent.Create(new { userId, message })
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ServiceToken.Create(config, "Transactions.Api"));
            (await http.SendAsync(req)).EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            log.LogWarning("Alert not sent: {Message}", ex.Message);
        }
    }
}
