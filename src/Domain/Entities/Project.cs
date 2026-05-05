namespace ProjectManagement.Domain.Entities;

/// <summary>
/// Represents a project in the Project Management system.
/// A project is an aggregate root that contains ProjectToDoItems.
/// </summary>
public class Project : BaseAuditableEntity
{
    /// <summary>
    /// The name/title of the project.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// A detailed description of the project.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The key identifier for the project (e.g., "PROJ", "PM1").
    /// </summary>
    public string ProjectKey { get; set; } = string.Empty;

    /// <summary>
    /// Navigation property for the project's to-do items.
    /// </summary>
    public IList<ProjectToDoItem> ToDoItems { get; private set; } = new List<ProjectToDoItem>();
}
