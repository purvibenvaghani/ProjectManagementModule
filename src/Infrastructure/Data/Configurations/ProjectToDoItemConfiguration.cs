using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Domain.Entities;
using ProjectManagement.Infrastructure.Identity;

namespace ProjectManagement.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework Core configuration for the ProjectToDoItem entity.
/// </summary>
public class ProjectToDoItemConfiguration : IEntityTypeConfiguration<ProjectToDoItem>
{
    public void Configure(EntityTypeBuilder<ProjectToDoItem> builder)
    {
        builder
            .Property(t => t.Title)
            .HasMaxLength(255)
            .IsRequired();

        builder
            .Property(t => t.Description)
            .HasMaxLength(2000);

        builder
            .Property(t => t.ReporterId)
            .HasMaxLength(255)
            .IsRequired();

        builder
            .Property(t => t.AssigneeId)
            .HasMaxLength(255);

        // Relationships
        builder
            .HasOne(t => t.Project)
            .WithMany(p => p.ToDoItems)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(t => t.Status)
            .WithMany(s => s.ProjectToDoItems)
            .HasForeignKey(t => t.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(t => t.ReporterId)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(t => t.AssigneeId)
            .OnDelete(DeleteBehavior.SetNull);

        // Indexes
        builder.HasIndex(t => t.ProjectId);
        builder.HasIndex(t => t.StatusId);
        builder.HasIndex(t => t.ReporterId);
        builder.HasIndex(t => t.AssigneeId);
    }
}
