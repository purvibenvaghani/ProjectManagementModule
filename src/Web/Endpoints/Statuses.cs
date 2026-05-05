using ProjectManagement.Application.Statuses.Commands.CreateStatus;
using ProjectManagement.Application.Statuses.Commands.DeleteStatus;
using ProjectManagement.Application.Statuses.Commands.UpdateStatus;
using ProjectManagement.Application.Statuses.Queries.GetStatuses;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ProjectManagement.Web.Endpoints;

public class Statuses : IEndpointGroup
{
    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        groupBuilder.MapGet(GetStatuses);
        groupBuilder.MapPost(CreateStatus);
        groupBuilder.MapPut("{id}", UpdateStatus);
        groupBuilder.MapDelete("{id}", DeleteStatus);
    }

    [EndpointSummary("Get all Statuses")]
    public static async Task<Ok<List<StatusDto>>> GetStatuses(ISender sender)
    {
        return TypedResults.Ok(await sender.Send(new GetStatusesQuery()));
    }

    [EndpointSummary("Create a Status")]
    public static async Task<Created<int>> CreateStatus(CreateStatusCommand command, ISender sender)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/statuses/{id}", id);
    }

    [EndpointSummary("Update a Status")]
    public static async Task<NoContent> UpdateStatus(int id, UpdateStatusCommand command, ISender sender)
    {
        await sender.Send(command with { Id = id });
        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a Status")]
    public static async Task<NoContent> DeleteStatus(int id, ISender sender)
    {
        await sender.Send(new DeleteStatusCommand(id));
        return TypedResults.NoContent();
    }
}
