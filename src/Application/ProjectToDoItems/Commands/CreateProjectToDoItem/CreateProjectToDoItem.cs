using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.ProjectToDoItems.Commands.CreateProjectToDoItem;

[Authorize]
public record CreateProjectToDoItemCommand : IRequest<int>
{
    public int ProjectId { get; init; }
    public string? Title { get; init; }
    public string? Description { get; init; }
    public DateTime? DueDate { get; init; }
    public int StatusId { get; init; }
    public string? AssigneeId { get; init; }
}

public class CreateProjectToDoItemCommandHandler : IRequestHandler<CreateProjectToDoItemCommand, int>
{
    private readonly IApplicationDbContext _context;
    private readonly IUser _currentUser;
    private readonly INotificationService _notifications;

    public CreateProjectToDoItemCommandHandler(
        IApplicationDbContext context,
        IUser currentUser,
        INotificationService notifications)
    {
        _context = context;
        _currentUser = currentUser;
        _notifications = notifications;
    }

    public async Task<int> Handle(CreateProjectToDoItemCommand request, CancellationToken cancellationToken)
    {
        var entity = new ProjectToDoItem
        {
            ProjectId = request.ProjectId,
            Title = request.Title!,
            Description = request.Description,
            DueDate = request.DueDate,
            StatusId = request.StatusId,
            ReporterId = _currentUser.Id!,
            AssigneeId = request.AssigneeId
        };

        _context.ProjectToDoItems.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await _notifications.NotifyProjectUpdatedAsync(
            request.ProjectId,
            "item-created",
            new { entity.Id, entity.ProjectId, entity.Title, entity.StatusId },
            cancellationToken);

        return entity.Id;
    }
}
