namespace ProjectManagement.Domain.Entities;

/// <summary>
/// Represents a status that can be assigned to a ProjectToDoItem.
/// This is modeled as an entity (not an enum) to allow unlimited statuses
/// and provide flexibility for future enhancements.
/// </summary>
public class Status : BaseEntity
{
    /// <summary>
    /// The name of the status (e.g., "To Do", "In Progress", "Done").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The display order of the status in the Kanban board and list views.
    /// Lower numbers appear first.
    /// </summary>
    public int Order { get; set; }

    /// <summary>
    /// Optional description of the status for administrative purposes.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Navigation property for associated ProjectToDoItems.
    /// </summary>
    public IList<ProjectToDoItem> ProjectToDoItems { get; private set; } = new List<ProjectToDoItem>();
}
