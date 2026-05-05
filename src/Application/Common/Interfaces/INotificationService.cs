namespace ProjectManagement.Application.Common.Interfaces;

public interface INotificationService
{
    /// <summary>
    /// Broadcasts a project update to all SignalR clients watching the given project.
    /// </summary>
    Task NotifyProjectUpdatedAsync(int projectId, string eventType, object payload, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends an in-app notification to a specific user (by userId).
    /// </summary>
    Task NotifyUserAsync(string userId, string eventType, object payload, CancellationToken cancellationToken = default);
}
