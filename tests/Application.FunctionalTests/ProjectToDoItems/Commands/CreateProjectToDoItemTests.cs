using ProjectManagement.Application.Common.Exceptions;
using ProjectManagement.Application.ProjectToDoItems.Commands.CreateProjectToDoItem;
using ProjectManagement.Application.Projects.Commands.CreateProject;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.FunctionalTests.ProjectToDoItems.Commands;

public class CreateProjectToDoItemTests : TestBase
{
    private async Task<(int projectId, int statusId)> SetupAsync()
    {
        await TestApp.RunAsDefaultUserAsync();
        var projectId = await TestApp.SendAsync(new CreateProjectCommand
        {
            Title = "My Project", ProjectKey = "MP1"
        });

        var status = await TestApp.FindAsync<Status>(1); // seeded "To Do" status
        return (projectId, status?.Id ?? 1);
    }

    [Test]
    public async Task ShouldRequireTitle()
    {
        var (projectId, statusId) = await SetupAsync();
        var command = new CreateProjectToDoItemCommand { ProjectId = projectId, StatusId = statusId };
        await Should.ThrowAsync<ValidationException>(() => TestApp.SendAsync(command));
    }

    [Test]
    public async Task ShouldAutoSetReporter()
    {
        var (projectId, statusId) = await SetupAsync();
        var userId = (await TestApp.RunAsDefaultUserAsync())!;

        var id = await TestApp.SendAsync(new CreateProjectToDoItemCommand
        {
            ProjectId = projectId,
            Title = "Fix issue",
            StatusId = statusId
        });

        var item = await TestApp.FindAsync<ProjectToDoItem>(id);

        item.ShouldNotBeNull();
        item!.ReporterId.ShouldBe(userId);
    }

    [Test]
    public async Task ShouldCreateItem()
    {
        var (projectId, statusId) = await SetupAsync();

        var id = await TestApp.SendAsync(new CreateProjectToDoItemCommand
        {
            ProjectId = projectId,
            Title = "Implement feature",
            Description = "Details here",
            StatusId = statusId,
            DueDate = DateTime.Today.AddDays(7)
        });

        var item = await TestApp.FindAsync<ProjectToDoItem>(id);

        item.ShouldNotBeNull();
        item!.Title.ShouldBe("Implement feature");
        item.Description.ShouldBe("Details here");
        item.ProjectId.ShouldBe(projectId);
        item.StatusId.ShouldBe(statusId);
    }
}
