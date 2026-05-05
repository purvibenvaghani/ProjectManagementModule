using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ProjectManagement.Web.Hubs;

[Authorize]
public class ProjectNotificationHub : Hub
{
    /// <summary>
    /// Client calls this to subscribe to live updates for a specific project.
    /// </summary>
    public Task JoinProject(string projectId) =>
        Groups.AddToGroupAsync(Context.ConnectionId, $"project-{projectId}");

    /// <summary>
    /// Client calls this to unsubscribe from a project's updates.
    /// </summary>
    public Task LeaveProject(string projectId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, $"project-{projectId}");
}
