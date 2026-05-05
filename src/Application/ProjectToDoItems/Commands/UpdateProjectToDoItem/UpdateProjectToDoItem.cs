using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;

namespace ProjectManagement.Application.ProjectToDoItems.Commands.UpdateProjectToDoItem;

[Authorize]
public record UpdateProjectToDoItemCommand : IRequest
{
    public int Id { get; init; }
    public string? Title { get; init; }
    public string? Description { get; init; }
    public DateTime? DueDate { get; init; }
}

public class UpdateProjectToDoItemCommandHandler : IRequestHandler<UpdateProjectToDoItemCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly INotificationService _notifications;

    public UpdateProjectToDoItemCommandHandler(IApplicationDbContext context, INotificationService notifications)
    {
        _context = context;
        _notifications = notifications;
    }

    public async Task Handle(UpdateProjectToDoItemCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProjectToDoItems.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, entity);

        entity.Title = request.Title!;
        entity.Description = request.Description;
        entity.DueDate = request.DueDate;

        await _context.SaveChangesAsync(cancellationToken);

        await _notifications.NotifyProjectUpdatedAsync(
            entity.ProjectId,
            "item-updated",
            new { entity.Id, entity.ProjectId, entity.Title },
            cancellationToken);
    }
}
