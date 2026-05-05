namespace ProjectManagement.Domain.Events;

/// <summary>
/// Domain event published when a ProjectToDoItem is assigned to a user.
/// This event triggers notification to the assignee.
/// </summary>
public class ProjectToDoItemAssignedEvent : BaseEvent
{
    public ProjectToDoItemAssignedEvent(ProjectToDoItem item, string assigneeId, string? assigneeName)
    {
        Item = item;
        AssigneeId = assigneeId;
        AssigneeName = assigneeName;
    }

    /// <summary>
    /// The to-do item that was assigned.
    /// </summary>
    public ProjectToDoItem Item { get; }

    /// <summary>
    /// The ID of the user to whom the item was assigned.
    /// </summary>
    public string AssigneeId { get; }

    /// <summary>
    /// The name of the user to whom the item was assigned.
    /// </summary>
    public string? AssigneeName { get; }
}
