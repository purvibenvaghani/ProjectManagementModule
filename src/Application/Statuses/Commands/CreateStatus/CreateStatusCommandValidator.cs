using Microsoft.EntityFrameworkCore;
using ProjectManagement.Application.Common.Interfaces;

namespace ProjectManagement.Application.Statuses.Commands.CreateStatus;

public class CreateStatusCommandValidator : AbstractValidator<CreateStatusCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateStatusCommandValidator(IApplicationDbContext context)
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

    private async Task<bool> BeUniqueName(string? name, CancellationToken cancellationToken) =>
        await _context.Statuses.AllAsync(s => s.Name != name, cancellationToken);
}
