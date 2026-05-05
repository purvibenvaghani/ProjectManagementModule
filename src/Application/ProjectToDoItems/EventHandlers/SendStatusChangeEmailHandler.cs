using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Domain.Events;
using Microsoft.Extensions.Logging;

namespace ProjectManagement.Application.ProjectToDoItems.EventHandlers;

public class SendStatusChangeEmailHandler : INotificationHandler<ProjectToDoItemStatusChangedEvent>
{
    private readonly IEmailService _emailService;
    private readonly IIdentityService _identityService;
    private readonly INotificationService _notifications;
    private readonly ILogger<SendStatusChangeEmailHandler> _logger;

    public SendStatusChangeEmailHandler(
        IEmailService emailService,
        IIdentityService identityService,
        INotificationService notifications,
        ILogger<SendStatusChangeEmailHandler> logger)
    {
        _emailService = emailService;
        _identityService = identityService;
        _notifications = notifications;
        _logger = logger;
    }

    public async Task Handle(ProjectToDoItemStatusChangedEvent notification, CancellationToken cancellationToken)
    {
        var reporterEmail = await _identityService.GetUserEmailAsync(notification.ReporterId);

        if (!string.IsNullOrWhiteSpace(reporterEmail))
        {
            var subject = $"[{notification.Item.Title}] Status changed to {notification.NewStatusName}";
            var body = $"""
                Hi {notification.ReporterName ?? "there"},

                The status of the following to-do item has changed:

                  Item:    {notification.Item.Title}
                  Project: {notification.Item.ProjectId}
                  From:    {notification.OldStatusName}
                  To:      {notification.NewStatusName}

                View the item: /projects/{notification.Item.ProjectId}/items/{notification.Item.Id}

                You are receiving this because you are the reporter for this item.
                """;

            await _emailService.SendAsync(reporterEmail, subject, body, cancellationToken);
        }
        else
        {
            _logger.LogWarning("Could not send status change email: reporter {ReporterId} has no email address", notification.ReporterId);
        }

        // Broadcast the status change to all viewers of the project for live Kanban/list updates
        await _notifications.NotifyProjectUpdatedAsync(
            notification.Item.ProjectId,
            "item-status-changed",
            new
            {
                notification.Item.Id,
                notification.Item.ProjectId,
                notification.Item.StatusId,
                notification.NewStatusName,
                notification.OldStatusName
            },
            cancellationToken);
    }
}
