using ProjectManagement.Application.ProjectToDoItems.Commands.AssignProjectToDoItem;
using ProjectManagement.Application.ProjectToDoItems.Commands.ChangeProjectToDoItemStatus;
using ProjectManagement.Application.ProjectToDoItems.Commands.CreateProjectToDoItem;
using ProjectManagement.Application.ProjectToDoItems.Commands.DeleteProjectToDoItem;
using ProjectManagement.Application.ProjectToDoItems.Commands.UpdateProjectToDoItem;
using ProjectManagement.Application.ProjectToDoItems.Queries.GetProjectToDoItemById;
using ProjectManagement.Application.ProjectToDoItems.Queries.GetProjectToDoItems;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ProjectManagement.Web.Endpoints;

public class ProjectToDoItems : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        groupBuilder.MapGet(GetProjectToDoItems);
        groupBuilder.MapGet(GetProjectToDoItemById, "{id}");
        groupBuilder.MapPost(CreateProjectToDoItem);
        groupBuilder.MapPut(UpdateProjectToDoItem, "{id}");
        groupBuilder.MapPut(AssignProjectToDoItem, "{id}/assign");
        groupBuilder.MapPut(ChangeProjectToDoItemStatus, "{id}/status");
        groupBuilder.MapDelete(DeleteProjectToDoItem, "{id}");
    }

    [EndpointSummary("Get To-Do Items for a Project")]
    public static async Task<Ok<List<ProjectToDoItemDto>>> GetProjectToDoItems(
        ISender sender, [FromQuery] int projectId)
    {
        return TypedResults.Ok(await sender.Send(new GetProjectToDoItemsQuery(projectId)));
    }

    [EndpointSummary("Get a To-Do Item by ID")]
    public static async Task<Ok<ProjectToDoItemDto>> GetProjectToDoItemById(ISender sender, int id)
    {
        return TypedResults.Ok(await sender.Send(new GetProjectToDoItemByIdQuery(id)));
    }

    [EndpointSummary("Create a To-Do Item")]
    public static async Task<Created<int>> CreateProjectToDoItem(ISender sender, CreateProjectToDoItemCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/ProjectToDoItems/{id}", id);
    }

    [EndpointSummary("Update a To-Do Item")]
    public static async Task<Results<NoContent, BadRequest>> UpdateProjectToDoItem(
        ISender sender, int id, UpdateProjectToDoItemCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();
        await sender.Send(command);
        return TypedResults.NoContent();
    }

    [EndpointSummary("Assign a To-Do Item to a user")]
    public static async Task<Results<NoContent, BadRequest>> AssignProjectToDoItem(
        ISender sender, int id, AssignProjectToDoItemCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();
        await sender.Send(command);
        return TypedResults.NoContent();
    }

    [EndpointSummary("Change the status of a To-Do Item")]
    public static async Task<Results<NoContent, BadRequest>> ChangeProjectToDoItemStatus(
        ISender sender, int id, ChangeProjectToDoItemStatusCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();
        await sender.Send(command);
        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a To-Do Item")]
    public static async Task<NoContent> DeleteProjectToDoItem(ISender sender, int id)
    {
        await sender.Send(new DeleteProjectToDoItemCommand(id));
        return TypedResults.NoContent();
    }
}
