using ProjectManagement.Application.Common.Interfaces;

namespace ProjectManagement.Application.Projects.Commands.DeleteProject;

public record DeleteProjectCommand(int Id) : IRequest;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Projects.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, entity);

        _context.Projects.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
