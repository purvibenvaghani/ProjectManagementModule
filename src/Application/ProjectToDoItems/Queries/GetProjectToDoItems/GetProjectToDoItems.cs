using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;

namespace ProjectManagement.Application.ProjectToDoItems.Queries.GetProjectToDoItems;

[Authorize]
public record GetProjectToDoItemsQuery(int ProjectId) : IRequest<List<ProjectToDoItemDto>>;

public class GetProjectToDoItemsQueryHandler : IRequestHandler<GetProjectToDoItemsQuery, List<ProjectToDoItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;

    public GetProjectToDoItemsQueryHandler(IApplicationDbContext context, IIdentityService identityService)
    {
        _context = context;
        _identityService = identityService;
    }

    public async Task<List<ProjectToDoItemDto>> Handle(GetProjectToDoItemsQuery request, CancellationToken cancellationToken)
    {
        var items = await _context.ProjectToDoItems
            .AsNoTracking()
            .Where(t => t.ProjectId == request.ProjectId)
            .Include(t => t.Status)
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
            .OrderBy(t => t.Id)
            .ToListAsync(cancellationToken);

        var users = await _identityService.GetUsersAsync();
        var userMap = users.ToDictionary(u => u.Id, u => u.UserName ?? u.Email ?? u.Id);

        foreach (var item in items)
        {
            userMap.TryGetValue(item.ReporterId, out var reporterName);
            item.ReporterName = reporterName;

            if (item.AssigneeId != null)
            {
                userMap.TryGetValue(item.AssigneeId, out var assigneeName);
                item.AssigneeName = assigneeName;
            }
        }

        return items;
    }
}
