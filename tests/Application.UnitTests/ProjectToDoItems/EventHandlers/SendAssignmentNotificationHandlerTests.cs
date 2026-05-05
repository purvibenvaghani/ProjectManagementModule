using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.ProjectToDoItems.EventHandlers;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Events;
using Shouldly;

namespace ProjectManagement.Application.UnitTests.ProjectToDoItems.EventHandlers;

public class SendAssignmentNotificationHandlerTests
{
    private Mock<INotificationService> _notifications = null!;
    private Mock<ILogger<SendAssignmentNotificationHandler>> _logger = null!;

    [SetUp]
    public void SetUp()
    {
        _notifications = new Mock<INotificationService>();
        _logger = new Mock<ILogger<SendAssignmentNotificationHandler>>();
    }

    [Test]
    public async Task Handle_NotifiesAssigneeWithItemUrl()
    {
        var item = new ProjectToDoItem { Id = 42, ProjectId = 7, Title = "Fix bug" };
        var evt = new ProjectToDoItemAssignedEvent(item, "user-abc", "Alice");
        var handler = new SendAssignmentNotificationHandler(_notifications.Object, _logger.Object);

        await handler.Handle(evt, CancellationToken.None);

        _notifications.Verify(n => n.NotifyUserAsync(
            "user-abc",
            "item-assigned",
            It.Is<object>(p => p.ToString()!.Contains("/projects/7/items/42")),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_BroadcastsProjectUpdate()
    {
        var item = new ProjectToDoItem { Id = 1, ProjectId = 5, Title = "Task" };
        var evt = new ProjectToDoItemAssignedEvent(item, "user-xyz", "Bob");
        var handler = new SendAssignmentNotificationHandler(_notifications.Object, _logger.Object);

        await handler.Handle(evt, CancellationToken.None);

        _notifications.Verify(n => n.NotifyProjectUpdatedAsync(
            5,
            "item-assigned",
            It.IsAny<object>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
