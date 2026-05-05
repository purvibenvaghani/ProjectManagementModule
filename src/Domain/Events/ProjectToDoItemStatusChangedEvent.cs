namespace ProjectManagement.Domain.Events;

/// <summary>
/// Domain event published when the status of a ProjectToDoItem changes.
/// This event triggers a notification to the reporter.
/// </summary>
public class ProjectToDoItemStatusChangedEvent : BaseEvent
{
    public ProjectToDoItemStatusChangedEvent(
        ProjectToDoItem item,
        string reporterId,
        string? reporterName,
        string oldStatusName,
        string newStatusName)
    {
        Item = item;
        ReporterId = reporterId;
        ReporterName = reporterName;
        OldStatusName = oldStatusName;
        NewStatusName = newStatusName;
    }

    /// <summary>
    /// The to-do item whose status changed.
    /// </summary>
    public ProjectToDoItem Item { get; }

    /// <summary>
    /// The ID of the user who reported the item.
    /// </summary>
    public string ReporterId { get; }

    /// <summary>
    /// The name of the user who reported the item.
    /// </summary>
    public string? ReporterName { get; }

    /// <summary>
    /// The previous status name.
    /// </summary>
    public string OldStatusName { get; }

    /// <summary>
    /// The new status name.
    /// </summary>
    public string NewStatusName { get; }
}
