using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Common.Exceptions;
using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.Common.Security;
using ValidationException = ProjectManagement.Application.Common.Exceptions.ValidationException;

namespace ProjectManagement.Application.Statuses.Commands.DeleteStatus;

[Authorize(Roles = "Administrator")]
public record DeleteStatusCommand(int Id) : IRequest;

public class DeleteStatusCommandHandler : IRequestHandler<DeleteStatusCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteStatusCommand request, CancellationToken cancellationToken)
    {
        var status = await _context.Statuses
            .Include(s => s.ProjectToDoItems)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        Guard.Against.NotFound(request.Id, status);

        if (status.ProjectToDoItems.Any())
        {
            throw new ValidationException(new[]
            {
                new ValidationFailure("Id",
                    $"Status '{status.Name}' cannot be deleted because it is assigned to one or more items.")
            });
        }

        _context.Statuses.Remove(status);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
