using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Statuses.Queries.GetStatuses;

public class StatusDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int Order { get; init; }
    public string? Description { get; init; }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<Status, StatusDto>();
        }
    }
}
