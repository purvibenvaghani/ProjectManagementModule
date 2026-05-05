using ProjectManagement.Application.Common.Interfaces;

namespace ProjectManagement.Application.ProjectToDoItems.Commands.CreateProjectToDoItem;

public class CreateProjectToDoItemCommandValidator : AbstractValidator<CreateProjectToDoItemCommand>
{
    public CreateProjectToDoItemCommandValidator(IApplicationDbContext context)
    {
        RuleFor(v => v.Title)
            .MaximumLength(255)
            .NotEmpty();

        RuleFor(v => v.Description)
            .MaximumLength(2000);

        RuleFor(v => v.ProjectId)
            .MustAsync(async (id, ct) => await context.Projects.AnyAsync(p => p.Id == id, ct))
            .WithMessage("Project not found.");

        RuleFor(v => v.StatusId)
            .MustAsync(async (id, ct) => await context.Statuses.AnyAsync(s => s.Id == id, ct))
            .WithMessage("Status not found.");
    }
}
