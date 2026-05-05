using ProjectManagement.Application.Common.Exceptions;
using ProjectManagement.Application.Projects.Commands.CreateProject;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.FunctionalTests.Projects.Commands;

public class CreateProjectTests : TestBase
{
    [Test]
    public async Task ShouldRequireTitle()
    {
        var command = new CreateProjectCommand { ProjectKey = "TST" };
        await Should.ThrowAsync<ValidationException>(() => TestApp.SendAsync(command));
    }

    [Test]
    public async Task ShouldRequireProjectKey()
    {
        var command = new CreateProjectCommand { Title = "My Project" };
        await Should.ThrowAsync<ValidationException>(() => TestApp.SendAsync(command));
    }

    [Test]
    public async Task ShouldRequireUniqueProjectKey()
    {
        await TestApp.RunAsDefaultUserAsync();
        await TestApp.SendAsync(new CreateProjectCommand { Title = "First", ProjectKey = "SAME" });

        await Should.ThrowAsync<ValidationException>(() =>
            TestApp.SendAsync(new CreateProjectCommand { Title = "Second", ProjectKey = "SAME" }));
    }

    [Test]
    public async Task ShouldCreateProject()
    {
        var userId = await TestApp.RunAsDefaultUserAsync();

        var id = await TestApp.SendAsync(new CreateProjectCommand
        {
            Title = "Test Project",
            ProjectKey = "TP1",
            Description = "A test project"
        });

        var project = await TestApp.FindAsync<Project>(id);

        project.ShouldNotBeNull();
        project!.Title.ShouldBe("Test Project");
        project.ProjectKey.ShouldBe("TP1");
        project.Description.ShouldBe("A test project");
        project.CreatedBy.ShouldBe(userId);
    }

    [Test]
    public async Task ShouldUppercaseProjectKey()
    {
        await TestApp.RunAsDefaultUserAsync();

        var id = await TestApp.SendAsync(new CreateProjectCommand
        {
            Title = "Test",
            ProjectKey = "lower"
        });

        var project = await TestApp.FindAsync<Project>(id);
        project!.ProjectKey.ShouldBe("LOWER");
    }
}
