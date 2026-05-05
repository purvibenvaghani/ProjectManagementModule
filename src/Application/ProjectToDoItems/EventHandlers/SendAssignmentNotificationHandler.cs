using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Domain.Events;
using Microsoft.Extensions.Logging;

namespace ProjectManagement.Application.ProjectToDoItems.EventHandlers;

public class SendAssignmentNotificationHandler : INotificationHandler<ProjectToDoItemAssignedEvent>
{
    private readonly INotificationService _notifications;
    private readonly ILogger<SendAssignmentNotificationHandler> _logger;

    public SendAssignmentNotificationHandler(INotificationService notifications, ILogger<SendAssignmentNotificationHandler> logger)
    {
        _notifications = notifications;
        _logger = logger;
    }

    public async Task Handle(ProjectToDoItemAssignedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Sending assignment notification for item {ItemId} to user {AssigneeId}",
            notification.Item.Id, notification.AssigneeId);

        await _notifications.NotifyUserAsync(
            notification.AssigneeId,
            "item-assigned",
            new
            {
                id = notification.Item.Id,
                projectId = notification.Item.ProjectId,
                title = notification.Item.Title,
                assigneeName = notification.AssigneeName,
                itemUrl = $"/projects/{notification.Item.ProjectId}?item={notification.Item.Id}"
            },
            cancellationToken);


        // Also broadcast the assignment to all viewers of the project for live Kanban/list updates
        await _notifications.NotifyProjectUpdatedAsync(
            notification.Item.ProjectId,
            "item-assigned",
            new
            {
                id = notification.Item.Id,
                projectId = notification.Item.ProjectId,
                assigneeId = notification.AssigneeId,
                assigneeName = notification.AssigneeName
            },
            cancellationToken);

    }
}
