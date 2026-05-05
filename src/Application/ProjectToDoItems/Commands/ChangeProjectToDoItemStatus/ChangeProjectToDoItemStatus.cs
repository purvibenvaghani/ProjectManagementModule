using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;

namespace ProjectManagement.Application.ProjectToDoItems.Commands.ChangeProjectToDoItemStatus;

[Authorize]
public record ChangeProjectToDoItemStatusCommand : IRequest
{
    public int Id { get; init; }
    public int StatusId { get; init; }
}

public class ChangeProjectToDoItemStatusCommandHandler : IRequestHandler<ChangeProjectToDoItemStatusCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;

    public ChangeProjectToDoItemStatusCommandHandler(IApplicationDbContext context, IIdentityService identityService)
    {
        _context = context;
        _identityService = identityService;
    }

    public async Task Handle(ChangeProjectToDoItemStatusCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProjectToDoItems
            .Include(t => t.Status)
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        Guard.Against.NotFound(request.Id, entity);

        var newStatus = await _context.Statuses.FindAsync([request.StatusId], cancellationToken);
        Guard.Against.NotFound(request.StatusId, newStatus);

        var reporterName = await _identityService.GetUserNameAsync(entity.ReporterId);

        // Raises ProjectToDoItemStatusChangedEvent if status actually changed
        entity.ChangeStatus(newStatus, reporterName);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
