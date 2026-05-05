using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;
using ProjectManagement.Application.ProjectToDoItems.Queries.GetProjectToDoItems;

namespace ProjectManagement.Application.ProjectToDoItems.Queries.GetProjectToDoItemById;

[Authorize]
public record GetProjectToDoItemByIdQuery(int Id) : IRequest<ProjectToDoItemDto>;

public class GetProjectToDoItemByIdQueryHandler : IRequestHandler<GetProjectToDoItemByIdQuery, ProjectToDoItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;

    public GetProjectToDoItemByIdQueryHandler(IApplicationDbContext context, IIdentityService identityService)
    {
        _context = context;
        _identityService = identityService;
    }

    public async Task<ProjectToDoItemDto> Handle(GetProjectToDoItemByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await _context.ProjectToDoItems
            .AsNoTracking()
            .Include(t => t.Status)
            .Where(t => t.Id == request.Id)
            .Select(t => new ProjectToDoItemDto
            {
                Id = t.Id,
                ProjectId = t.ProjectId,
                Title = t.Title,
                Description = t.Description,
                DueDate = t.DueDate,
                StatusId = t.StatusId,
                StatusName = t.Status.Name,
                StatusOrder = t.Status.Order,
                ReporterId = t.ReporterId,
                AssigneeId = t.AssigneeId
            })
            .FirstOrDefaultAsync(cancellationToken);

        Guard.Against.NotFound(request.Id, item);

        var users = await _identityService.GetUsersAsync();
        var userMap = users.ToDictionary(u => u.Id, u => u.UserName ?? u.Email ?? u.Id);

        userMap.TryGetValue(item.ReporterId, out var reporterName);
        item.ReporterName = reporterName;

        if (item.AssigneeId != null)
        {
            userMap.TryGetValue(item.AssigneeId, out var assigneeName);
            item.AssigneeName = assigneeName;
        }

        return item;
    }
}
