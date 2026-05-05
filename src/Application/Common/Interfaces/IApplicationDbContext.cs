using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<TodoList> TodoLists { get; }

    DbSet<TodoItem> TodoItems { get; }

    DbSet<Project> Projects { get; }

    DbSet<ProjectToDoItem> ProjectToDoItems { get; }

    DbSet<Status> Statuses { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
