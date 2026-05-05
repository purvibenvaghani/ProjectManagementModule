using ProjectManagement.Domain.Events;

namespace ProjectManagement.Domain.Entities;

public class ProjectToDoItem : BaseAuditableEntity
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public int ProjectId { get; set; }

    public Project Project { get; set; } = null!;

    public int StatusId { get; set; }

    public Status Status { get; set; } = null!;

    /// <summary>
    /// Automatically set to the authenticated user who created this item.
    /// </summary>
    public string ReporterId { get; set; } = string.Empty;

    public string? AssigneeId { get; set; }

    /// <summary>
    /// Assigns the item to a user and raises a domain event so the assignee gets notified.
    /// No event is raised when the assignee is unchanged.
    /// </summary>
    public void Assign(string assigneeId, string? assigneeName)
    {
        if (AssigneeId == assigneeId) return;
        AssigneeId = assigneeId;
        AddDomainEvent(new ProjectToDoItemAssignedEvent(this, assigneeId, assigneeName));
    }

    /// <summary>
    /// Changes the status and raises a domain event so the reporter gets notified by email.
    /// Requires the current Status navigation property to be loaded to capture the old status name.
    /// No event is raised when the status is unchanged.
    /// </summary>
    public void ChangeStatus(Status newStatus, string? reporterName)
    {
        if (StatusId == newStatus.Id) return;
        var oldStatusName = Status?.Name ?? string.Empty;
        StatusId = newStatus.Id;
        Status = newStatus;
        AddDomainEvent(new ProjectToDoItemStatusChangedEvent(this, ReporterId, reporterName, oldStatusName, newStatus.Name));
    }
}
