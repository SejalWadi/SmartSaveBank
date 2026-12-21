using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SavingsGoals.Api.Clients;
using SavingsGoals.Api.Data;
using SavingsGoals.Api.Models;
using SmartSave.Shared;

namespace SavingsGoals.Api.Controllers;

[ApiController]
[Route("api/goals")]
[Authorize(Roles = "Customer")]
public class GoalsController(GoalsDb db, TransactionsClient transactions) : ControllerBase
{
    [HttpGet("my")]
    public async Task<IActionResult> My() =>
        Ok(await db.SavingsGoals.Where(g => g.UserId == User.UserId()).OrderBy(g => g.Id).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateGoalRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name) || req.TargetAmount <= 0 || req.AutoSaveAmount < 0)
            return BadRequest("Name and a target above 0 are required.");
        var goal = new SavingsGoal
        {
            UserId = User.UserId(),
            Name = req.Name.Trim(),
            Icon = string.IsNullOrWhiteSpace(req.Icon) ? "🎯" : req.Icon,
            TargetAmount = req.TargetAmount,
            AutoSaveAmount = req.AutoSaveAmount
        };
        db.SavingsGoals.Add(goal);
        await db.SaveChangesAsync();
        return Ok(goal);
    }

    [HttpPost("{id:int}/add")]
    public async Task<IActionResult> Add(int id, AddMoneyRequest req)
    {
        var goal = await FindMine(id);
        if (goal is null) return NotFound("Goal not found.");
        var error = await Save(goal, req.Amount);
        return error is null ? Ok(goal) : BadRequest(error);
    }

    [HttpPost("auto-save")]
    public async Task<IActionResult> AutoSave()
    {
        var goals = await db.SavingsGoals.Where(g => g.UserId == User.UserId() && g.AutoSaveAmount > 0).ToListAsync();
        var results = new List<string>();
        foreach (var goal in goals.Where(g => !g.IsCompleted))
        {
            var error = await Save(goal, goal.AutoSaveAmount);
            results.Add(error is null ? $"{goal.Name}: saved ✔" : $"{goal.Name}: {error}");
        }
        return Ok(results.Count == 0 ? ["No goal needs auto-save."] : results);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Close(int id)
    {
        var goal = await FindMine(id);
        if (goal is null) return NotFound("Goal not found.");
        if (goal.SavedAmount > 0)
        {
            var error = await transactions.MoveAsync(goal.UserId, "credit", goal.SavedAmount, "GoalReturn", $"Goal closed: {goal.Name}");
            if (error is not null) return BadRequest(error);
        }
        db.SavingsGoals.Remove(goal);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private Task<SavingsGoal?> FindMine(int id) =>
        db.SavingsGoals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == User.UserId());

    private async Task<string?> Save(SavingsGoal goal, decimal amount)
    {
        if (amount <= 0) return "Amount must be more than 0.";
        if (goal.IsCompleted) return "Goal already completed.";
        amount = Math.Min(amount, goal.TargetAmount - goal.SavedAmount);
        var error = await transactions.MoveAsync(goal.UserId, "debit", amount, "GoalSave", $"Saved for {goal.Name}");
        if (error is not null) return error;
        goal.SavedAmount += amount;
        await db.SaveChangesAsync();
        return null;
    }
}
