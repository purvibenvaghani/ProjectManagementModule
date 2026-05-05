using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Statuses.Commands.CreateStatus;

[Authorize(Roles = "Administrator")]
public record CreateStatusCommand : IRequest<int>
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public int Order { get; init; }
}

public class CreateStatusCommandHandler : IRequestHandler<CreateStatusCommand, int>
{
    private readonly IApplicationDbContext _context;

    public CreateStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> Handle(CreateStatusCommand request, CancellationToken cancellationToken)
    {
        var entity = new Status
        {
            Name = request.Name!,
            Description = request.Description,
            Order = request.Order
        };

        _context.Statuses.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}
