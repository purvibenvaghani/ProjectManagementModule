using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Projects.Queries.GetProjects;

public class ProjectDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string ProjectKey { get; init; } = string.Empty;
    public int ItemCount { get; init; }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Project, ProjectDto>()
                .ForMember(d => d.ItemCount, opt => opt.MapFrom(s => s.ToDoItems.Count));
        }
    }
}
