using Microsoft.EntityFrameworkCore;

namespace Accounts.Api.Models;

public class Account
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string AccountNumber { get; set; } = "";
    public string HolderName { get; set; } = "";
    [Precision(18, 2)]
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record AmountRequest(decimal Amount);
