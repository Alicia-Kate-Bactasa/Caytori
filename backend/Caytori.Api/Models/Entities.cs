namespace Caytori.Api.Models;

public class Company
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public bool AllowReopen { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public class AppUser
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "normal_employee";
    public string? Department { get; set; }
    public string? Tier { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Ticket
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Subject { get; set; } = "";
    public string Description { get; set; } = "";
    public Guid ReporterId { get; set; }
    public Guid? AssigneeId { get; set; }
    public string? Department { get; set; }
    public string Category { get; set; } = "Other";
    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "OPEN";
    public string? EscalationTier { get; set; }
    public string? EscalationReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public List<TicketComment> Comments { get; set; } = new();
    public List<TicketActivity> Activity { get; set; } = new();
}

public class TicketComment
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Guid AuthorId { get; set; }
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

public class TicketActivity
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Guid? ActorId { get; set; }
    public string Action { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
