using Caytori.Api.Data;
using Caytori.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Caytori.Api.Controllers;

public record CreateTicketRequest(string Subject, string? Description, Guid ReporterId, string? Department, string Category, string Priority);
public record UpdateTicketRequest(string? Status, Guid? AssigneeId, string? Priority, Guid? ActorId);
public record AddCommentRequest(Guid AuthorId, string Body);

// NOTE: tenant scoping is by route until real auth lands; every query is filtered by companyId.
[ApiController]
[Route("api/companies/{companyId:guid}/tickets")]
public class TicketsController(CaytoriDbContext db) : ControllerBase
{
    static readonly string[] Statuses = ["OPEN", "IN_PROGRESS", "RESOLVED", "CLOSED"];
    static readonly string[] Priorities = ["Low", "Medium", "High", "Critical"];

    [HttpGet]
    public async Task<IActionResult> List(Guid companyId, [FromQuery] string? status, [FromQuery] Guid? assigneeId, [FromQuery] Guid? reporterId)
    {
        var q = db.Tickets.AsNoTracking().Where(t => t.CompanyId == companyId);
        if (status is not null) q = q.Where(t => t.Status == status);
        if (assigneeId is not null) q = q.Where(t => t.AssigneeId == assigneeId);
        if (reporterId is not null) q = q.Where(t => t.ReporterId == reporterId);
        return Ok(await q.OrderByDescending(t => t.CreatedAt).ToListAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid companyId, Guid id)
    {
        var t = await db.Tickets.AsNoTracking().Include(x => x.Comments).Include(x => x.Activity)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId);
        return t is null ? NotFound() : Ok(t);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Guid companyId, CreateTicketRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Subject)) return BadRequest("Subject is required.");
        if (!Priorities.Contains(r.Priority)) return BadRequest("Invalid priority.");
        if (!await db.Users.AnyAsync(u => u.Id == r.ReporterId && u.CompanyId == companyId))
            return BadRequest("Reporter not found in this company.");

        var now = DateTime.UtcNow;
        var t = new Ticket
        {
            Id = Guid.NewGuid(), CompanyId = companyId, Subject = r.Subject.Trim(),
            Description = r.Description ?? "", ReporterId = r.ReporterId, Department = r.Department,
            Category = r.Category, Priority = r.Priority, Status = "OPEN", CreatedAt = now, UpdatedAt = now,
        };
        t.Activity.Add(new TicketActivity { Id = Guid.NewGuid(), ActorId = r.ReporterId, Action = "Ticket opened", CreatedAt = now });
        db.Tickets.Add(t);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { companyId, id = t.Id }, t);
    }

    [HttpPatch("{id:guid}")]
    public async Task<IActionResult> Update(Guid companyId, Guid id, UpdateTicketRequest r)
    {
        var t = await db.Tickets.Include(x => x.Activity).FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId);
        if (t is null) return NotFound();
        var now = DateTime.UtcNow;

        if (r.Status is not null && r.Status != t.Status)
        {
            if (!Statuses.Contains(r.Status)) return BadRequest("Invalid status.");
            if (t.Status == "CLOSED")
            {
                var allow = await db.Companies.Where(c => c.Id == companyId).Select(c => c.AllowReopen).FirstAsync();
                if (!allow) return Conflict("Reopening closed tickets is disabled for this company.");
            }
            t.Activity.Add(new TicketActivity { Id = Guid.NewGuid(), ActorId = r.ActorId, Action = $"Status {t.Status} → {r.Status}", CreatedAt = now });
            t.Status = r.Status;
            t.ResolvedAt = r.Status is "RESOLVED" or "CLOSED" ? t.ResolvedAt ?? now : null;
        }
        if (r.AssigneeId is not null && r.AssigneeId != t.AssigneeId)
        {
            if (!await db.Users.AnyAsync(u => u.Id == r.AssigneeId && u.CompanyId == companyId && u.Role != "normal_employee"))
                return BadRequest("Assignee must be IT staff in this company.");
            t.Activity.Add(new TicketActivity { Id = Guid.NewGuid(), ActorId = r.ActorId, Action = "Assignee changed", CreatedAt = now });
            t.AssigneeId = r.AssigneeId;
            if (t.Status == "OPEN") t.Status = "IN_PROGRESS";
        }
        if (r.Priority is not null && r.Priority != t.Priority)
        {
            if (!Priorities.Contains(r.Priority)) return BadRequest("Invalid priority.");
            t.Activity.Add(new TicketActivity { Id = Guid.NewGuid(), ActorId = r.ActorId, Action = $"Priority {t.Priority} → {r.Priority}", CreatedAt = now });
            t.Priority = r.Priority;
        }
        t.UpdatedAt = now;
        await db.SaveChangesAsync();
        return Ok(t);
    }

    [HttpPost("{id:guid}/comments")]
    public async Task<IActionResult> AddComment(Guid companyId, Guid id, AddCommentRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Body)) return BadRequest("Comment body is required.");
        var t = await db.Tickets.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId);
        if (t is null) return NotFound();
        if (!await db.Users.AnyAsync(u => u.Id == r.AuthorId && u.CompanyId == companyId))
            return BadRequest("Author not found in this company.");
        var c = new TicketComment { Id = Guid.NewGuid(), TicketId = id, AuthorId = r.AuthorId, Body = r.Body.Trim(), CreatedAt = DateTime.UtcNow };
        db.TicketComments.Add(c);
        t.UpdatedAt = c.CreatedAt;
        await db.SaveChangesAsync();
        return Created($"api/companies/{companyId}/tickets/{id}", c);
    }
}
