namespace ProjectManagement.Application.Projects.Commands.UpdateProject;

public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectCommandValidator()
    {
        RuleFor(v => v.Title)
            .MaximumLength(255)
            .NotEmpty();
    }
}
