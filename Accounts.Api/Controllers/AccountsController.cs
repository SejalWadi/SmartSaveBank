using Accounts.Api.Data;
using Accounts.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartSave.Shared;

namespace Accounts.Api.Controllers;

[ApiController]
[Route("api/accounts")]
[Authorize]
public class AccountsController(AccountsDb db) : ControllerBase
{
    [HttpPost("open")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Open()
    {
        var userId = User.UserId();
        if (await db.Accounts.AnyAsync(a => a.UserId == userId))
            return Conflict("You already have an account.");
        var account = new Account
        {
            UserId = userId,
            HolderName = User.Identity!.Name!,
            AccountNumber = "SS" + Random.Shared.Next(10000000, 99999999)
        };
        db.Accounts.Add(account);
        await db.SaveChangesAsync();
        return Ok(account);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> My()
    {
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.UserId == User.UserId());
        return account is null ? NotFound("No account yet.") : Ok(account);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> All() =>
        Ok(await db.Accounts.OrderByDescending(a => a.Balance).ToListAsync());

    [HttpGet("by-user/{userId:int}")]
    [Authorize(Roles = "Service")]
    public async Task<IActionResult> ByUser(int userId)
    {
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.UserId == userId);
        return account is null ? NotFound("This customer has no account yet.") : Ok(account);
    }

    [HttpGet("by-number/{number}")]
    [Authorize(Roles = "Service")]
    public async Task<IActionResult> ByNumber(string number)
    {
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == number);
        return account is null ? NotFound("No account with this number.") : Ok(account);
    }

    [HttpPost("{number}/credit")]
    [Authorize(Roles = "Service")]
    public Task<IActionResult> Credit(string number, AmountRequest req) => Change(number, req.Amount);

    [HttpPost("{number}/debit")]
    [Authorize(Roles = "Service")]
    public Task<IActionResult> Debit(string number, AmountRequest req) => Change(number, -req.Amount);

    private async Task<IActionResult> Change(string number, decimal change)
    {
        if (change == 0) return BadRequest("Amount must be more than 0.");
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.AccountNumber == number);
        if (account is null) return NotFound("No account with this number.");
        if (account.Balance + change < 0) return BadRequest("Not enough balance.");
        account.Balance += change;
        await db.SaveChangesAsync();
        return Ok(account);
    }
}
