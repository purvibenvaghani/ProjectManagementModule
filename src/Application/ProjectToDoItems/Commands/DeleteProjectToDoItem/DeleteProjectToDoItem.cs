using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;

namespace ProjectManagement.Application.ProjectToDoItems.Commands.DeleteProjectToDoItem;

[Authorize]
public record DeleteProjectToDoItemCommand(int Id) : IRequest;

public class DeleteProjectToDoItemCommandHandler : IRequestHandler<DeleteProjectToDoItemCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly INotificationService _notifications;

    public DeleteProjectToDoItemCommandHandler(IApplicationDbContext context, INotificationService notifications)
    {
        _context = context;
        _notifications = notifications;
    }

    public async Task Handle(DeleteProjectToDoItemCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProjectToDoItems.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, entity);

        var projectId = entity.ProjectId;

        _context.ProjectToDoItems.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);

        await _notifications.NotifyProjectUpdatedAsync(
            projectId,
            "item-deleted",
            new { Id = request.Id, ProjectId = projectId },
            cancellationToken);
    }
}
