using Microsoft.AspNetCore.SignalR;
using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Web.Hubs;

namespace ProjectManagement.Web.Services;

public class SignalRNotificationService : INotificationService
{
    private readonly IHubContext<ProjectNotificationHub> _hubContext;

    public SignalRNotificationService(IHubContext<ProjectNotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyProjectUpdatedAsync(int projectId, string eventType, object payload, CancellationToken cancellationToken = default) =>
        _hubContext.Clients
            .Group($"project-{projectId}")
            .SendAsync("ProjectUpdated", new { eventType, payload }, cancellationToken);

    public Task NotifyUserAsync(string userId, string eventType, object payload, CancellationToken cancellationToken = default) =>
        _hubContext.Clients
            .User(userId)
            .SendAsync("UserNotification", new { eventType, payload }, cancellationToken);
}
