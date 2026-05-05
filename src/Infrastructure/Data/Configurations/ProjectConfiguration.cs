using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework Core configuration for the Project entity.
/// </summary>
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder
            .Property(p => p.Title)
            .HasMaxLength(255)
            .IsRequired();

        builder
            .Property(p => p.Description)
            .HasMaxLength(2000);

        builder
            .Property(p => p.ProjectKey)
            .HasMaxLength(10)
            .IsRequired();

        builder.HasIndex(p => p.ProjectKey).IsUnique();

        builder
            .HasMany(p => p.ToDoItems)
            .WithOne(t => t.Project)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
