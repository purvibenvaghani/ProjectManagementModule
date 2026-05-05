using NUnit.Framework;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Domain.Events;
using Shouldly;

namespace ProjectManagement.Domain.UnitTests.Entities;

public class ProjectToDoItemTests
{
    private static Status MakeStatus(int id, string name) =>
        new() { Id = id, Name = name, Order = id };

    private static ProjectToDoItem MakeItem(int statusId = 1, string? assigneeId = null)
    {
        var status = MakeStatus(statusId, statusId == 1 ? "To Do" : "In Progress");
        return new ProjectToDoItem
        {
            Title = "Test Item",
            ProjectId = 1,
            ReporterId = "reporter-id",
            StatusId = statusId,
            Status = status,
            AssigneeId = assigneeId
        };
    }

    [Test]
    public void Assign_WhenAssigneeChanges_RaisesAssignedEvent()
    {
        var item = MakeItem();

        item.Assign("new-user-id", "New User");

        var evt = item.DomainEvents.OfType<ProjectToDoItemAssignedEvent>().SingleOrDefault();
        evt.ShouldNotBeNull();
        evt!.AssigneeId.ShouldBe("new-user-id");
        evt.AssigneeName.ShouldBe("New User");
    }

    [Test]
    public void Assign_WhenAssigneeUnchanged_DoesNotRaiseEvent()
    {
        var item = MakeItem(assigneeId: "same-user");

        item.Assign("same-user", "Same User");

        item.DomainEvents.OfType<ProjectToDoItemAssignedEvent>().ShouldBeEmpty();
    }

    [Test]
    public void Assign_UpdatesAssigneeId()
    {
        var item = MakeItem();

        item.Assign("user-123", "User 123");

        item.AssigneeId.ShouldBe("user-123");
    }

    [Test]
    public void ChangeStatus_WhenStatusChanges_RaisesStatusChangedEvent()
    {
        var item = MakeItem(statusId: 1);
        var newStatus = MakeStatus(2, "In Progress");

        item.ChangeStatus(newStatus, "Reporter Name");

        var evt = item.DomainEvents.OfType<ProjectToDoItemStatusChangedEvent>().SingleOrDefault();
        evt.ShouldNotBeNull();
        evt!.OldStatusName.ShouldBe("To Do");
        evt.NewStatusName.ShouldBe("In Progress");
        evt.ReporterId.ShouldBe("reporter-id");
    }

    [Test]
    public void ChangeStatus_WhenStatusUnchanged_DoesNotRaiseEvent()
    {
        var item = MakeItem(statusId: 1);
        var sameStatus = MakeStatus(1, "To Do");

        item.ChangeStatus(sameStatus, "Reporter Name");

        item.DomainEvents.OfType<ProjectToDoItemStatusChangedEvent>().ShouldBeEmpty();
    }

    [Test]
    public void ChangeStatus_UpdatesStatusAndStatusId()
    {
        var item = MakeItem(statusId: 1);
        var newStatus = MakeStatus(3, "Done");

        item.ChangeStatus(newStatus, null);

        item.StatusId.ShouldBe(3);
        item.Status.Name.ShouldBe("Done");
    }
}
