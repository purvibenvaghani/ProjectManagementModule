using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using ProjectManagement.Application.Common.Interfaces;
using ProjectManagement.Application.ProjectToDoItems.EventHandlers;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Events;
using Shouldly;

namespace ProjectManagement.Application.UnitTests.ProjectToDoItems.EventHandlers;

public class SendStatusChangeEmailHandlerTests
{
    private Mock<IEmailService> _emailService = null!;
    private Mock<IIdentityService> _identityService = null!;
    private Mock<INotificationService> _notifications = null!;
    private Mock<ILogger<SendStatusChangeEmailHandler>> _logger = null!;

    [SetUp]
    public void SetUp()
    {
        _emailService = new Mock<IEmailService>();
        _identityService = new Mock<IIdentityService>();
        _notifications = new Mock<INotificationService>();
        _logger = new Mock<ILogger<SendStatusChangeEmailHandler>>();
    }

    [Test]
    public async Task Handle_SendsEmailToReporter()
    {
        _identityService.Setup(s => s.GetUserEmailAsync("reporter-id"))
            .ReturnsAsync("reporter@example.com");

        var item = new ProjectToDoItem { Id = 10, ProjectId = 3, Title = "Deploy feature" };
        var evt = new ProjectToDoItemStatusChangedEvent(item, "reporter-id", "Reporter", "To Do", "In Progress");
        var handler = new SendStatusChangeEmailHandler(_emailService.Object, _identityService.Object, _notifications.Object, _logger.Object);

        await handler.Handle(evt, CancellationToken.None);

        _emailService.Verify(e => e.SendAsync(
            "reporter@example.com",
            It.Is<string>(s => s.Contains("In Progress")),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Handle_WhenNoEmail_SkipsSendingEmail()
    {
        _identityService.Setup(s => s.GetUserEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((string?)null);

        var item = new ProjectToDoItem { Id = 10, ProjectId = 3, Title = "Task" };
        var evt = new ProjectToDoItemStatusChangedEvent(item, "reporter-id", "Reporter", "To Do", "Done");
        var handler = new SendStatusChangeEmailHandler(_emailService.Object, _identityService.Object, _notifications.Object, _logger.Object);

        await handler.Handle(evt, CancellationToken.None);

        _emailService.Verify(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task Handle_BroadcastsProjectUpdate()
    {
        _identityService.Setup(s => s.GetUserEmailAsync(It.IsAny<string>()))
            .ReturnsAsync("reporter@example.com");

        var item = new ProjectToDoItem { Id = 10, ProjectId = 3, Title = "Task" };
        var evt = new ProjectToDoItemStatusChangedEvent(item, "reporter-id", "Reporter", "To Do", "Done");
        var handler = new SendStatusChangeEmailHandler(_emailService.Object, _identityService.Object, _notifications.Object, _logger.Object);

        await handler.Handle(evt, CancellationToken.None);

        _notifications.Verify(n => n.NotifyProjectUpdatedAsync(
            3,
            "item-status-changed",
            It.IsAny<object>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
