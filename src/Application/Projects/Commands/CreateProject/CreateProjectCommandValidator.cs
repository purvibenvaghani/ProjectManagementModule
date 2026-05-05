using ProjectManagement.Application.Common.Interfaces;

namespace ProjectManagement.Application.Projects.Commands.CreateProject;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateProjectCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(v => v.Title)
            .MaximumLength(255)
            .NotEmpty();

        RuleFor(v => v.ProjectKey)
            .MaximumLength(10)
            .NotEmpty()
            .MustAsync(BeUniqueProjectKey)
            .WithMessage("The specified project key already exists.");
    }

    private async Task<bool> BeUniqueProjectKey(string? projectKey, CancellationToken cancellationToken) =>
        await _context.Projects
            .AllAsync(p => p.ProjectKey != projectKey!.ToUpperInvariant(), cancellationToken);
}
