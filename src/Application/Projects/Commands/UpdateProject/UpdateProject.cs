using ProjectManagement.Application.Common.Interfaces;

namespace ProjectManagement.Application.Projects.Commands.UpdateProject;

public record UpdateProjectCommand : IRequest
{
    public int Id { get; init; }
    public string? Title { get; init; }
    public string? Description { get; init; }
}

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateProjectCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Projects.FindAsync([request.Id], cancellationToken);
        Guard.Against.NotFound(request.Id, entity);

        entity.Title = request.Title!;
        entity.Description = request.Description;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
