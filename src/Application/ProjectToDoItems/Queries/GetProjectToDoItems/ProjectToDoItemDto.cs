namespace ProjectManagement.Application.ProjectToDoItems.Queries.GetProjectToDoItems;

public class ProjectToDoItemDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public int StatusOrder { get; set; }
    public string ReporterId { get; set; } = string.Empty;
    public string? ReporterName { get; set; }
    public string? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
}
