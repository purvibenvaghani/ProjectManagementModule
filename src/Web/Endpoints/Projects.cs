using ProjectManagement.Application.Projects.Commands.CreateProject;
using ProjectManagement.Application.Projects.Commands.DeleteProject;
using ProjectManagement.Application.Projects.Commands.UpdateProject;
using ProjectManagement.Application.Projects.Queries.GetProjects;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ProjectManagement.Web.Endpoints;

public class Projects : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        groupBuilder.MapGet(GetProjects);
        groupBuilder.MapPost(CreateProject);
        groupBuilder.MapPut(UpdateProject, "{id}");
        groupBuilder.MapDelete(DeleteProject, "{id}");
    }

    [EndpointSummary("Get all Projects")]
    public static async Task<Ok<List<ProjectDto>>> GetProjects(ISender sender)
    {
        return TypedResults.Ok(await sender.Send(new GetProjectsQuery()));
    }

    [EndpointSummary("Create a Project")]
    public static async Task<Created<int>> CreateProject(ISender sender, CreateProjectCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/Projects/{id}", id);
    }

    [EndpointSummary("Update a Project")]
    public static async Task<Results<NoContent, BadRequest>> UpdateProject(ISender sender, int id, UpdateProjectCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();
        await sender.Send(command);
        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a Project")]
    public static async Task<NoContent> DeleteProject(ISender sender, int id)
    {
        await sender.Send(new DeleteProjectCommand(id));
        return TypedResults.NoContent();
    }
}
