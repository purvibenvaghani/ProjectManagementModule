using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;

namespace ProjectManagement.Application.ProjectToDoItems.Commands.AssignProjectToDoItem;

[Authorize]
public record AssignProjectToDoItemCommand : IRequest
{
    public int Id { get; init; }
    public string? AssigneeId { get; init; }
}

public class AssignProjectToDoItemCommandHandler : IRequestHandler<AssignProjectToDoItemCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;

    public AssignProjectToDoItemCommandHandler(IApplicationDbContext context, IIdentityService identityService)
    {
        _context = context;
        _identityService = identityService;
    }

    public async Task Handle(AssignProjectToDoItemCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProjectToDoItems.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, entity);

        string? assigneeName = null;
        if (request.AssigneeId != null)
        {
            assigneeName = await _identityService.GetUserNameAsync(request.AssigneeId);
        }

        // Raises ProjectToDoItemAssignedEvent if assignee actually changed
        entity.Assign(request.AssigneeId!, assigneeName);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
