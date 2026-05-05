using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Common.Interfaces;

namespace ProjectManagement.Application.Statuses.Commands.UpdateStatus;

public class UpdateStatusCommandValidator : AbstractValidator<UpdateStatusCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateStatusCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Name)
            .MaximumLength(100)
            .NotEmpty()
            .MustAsync(BeUniqueName)
            .WithMessage("A status with this name already exists.");

        RuleFor(v => v.Description)
            .MaximumLength(500);

        RuleFor(v => v.Order)
            .GreaterThan(0)
            .WithMessage("Order must be greater than 0.");
    }

    private async Task<bool> BeUniqueName(UpdateStatusCommand command, string? name, CancellationToken cancellationToken) =>
        await _context.Statuses.AllAsync(s => s.Id == command.Id || s.Name != name, cancellationToken);
}
