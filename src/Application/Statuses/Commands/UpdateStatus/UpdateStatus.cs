using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;

namespace ProjectManagement.Application.Statuses.Commands.UpdateStatus;

[Authorize(Roles = "Administrator")]
public record UpdateStatusCommand : IRequest
{
    public int Id { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public int Order { get; init; }
}

public class UpdateStatusCommandHandler : IRequestHandler<UpdateStatusCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateStatusCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Statuses.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, entity);

        entity.Name = request.Name!;
        entity.Description = request.Description;
        entity.Order = request.Order;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
