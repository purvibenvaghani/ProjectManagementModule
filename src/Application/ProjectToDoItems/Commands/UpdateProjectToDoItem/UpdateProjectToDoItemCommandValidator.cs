namespace ProjectManagement.Application.ProjectToDoItems.Commands.UpdateProjectToDoItem;

public class UpdateProjectToDoItemCommandValidator : AbstractValidator<UpdateProjectToDoItemCommand>
{
    public UpdateProjectToDoItemCommandValidator()
    {
        RuleFor(v => v.Title)
            .MaximumLength(255)
            .NotEmpty();

        RuleFor(v => v.Description)
            .MaximumLength(2000);
    }
}
