using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Notifications.Api.Data;
using Notifications.Api.Models;
using SmartSave.Shared;

namespace Notifications.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController(NotificationsDb db) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Service")]
    public async Task<IActionResult> Send(SendRequest req)
    {
        var n = new Notification { UserId = req.UserId, Message = req.Message };
        db.Notifications.Add(n);
        await db.SaveChangesAsync();
        return Ok(n);
    }

    [HttpGet("my")]
    public async Task<IActionResult> My() =>
        Ok(await db.Notifications.Where(n => n.UserId == User.UserId())
            .OrderByDescending(n => n.Id).Take(50).ToListAsync());

    [HttpPut("read-all")]
    public async Task<IActionResult> ReadAll()
    {
        await db.Notifications.Where(n => n.UserId == User.UserId() && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        return NoContent();
    }
}
