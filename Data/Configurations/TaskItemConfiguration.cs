using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Data.Configurations;

// Purpose:     Fluent API mapping for the TaskItem entity, including the
//              foreign-key relationships that wire the schema together.
// Why it exists: One place to read "what does the tasks table look like
//              and how does it relate to users and projects". The cascade
//              rules below are *important business decisions* documented here
//              so future contributors don't have to dig through the service
//              layer to understand them.
// Pipeline role: Discovered at startup by AppDbContext.
public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("tasks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("id");

        builder.Property(t => t.Title)
            .HasColumnName("title")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasColumnName("description")
            .HasMaxLength(1000);

        // Enums stored as int by default. This is a deliberate choice for
        // storage efficiency; the API surface serializes them as strings
        // (see Program.cs JsonStringEnumConverter).
        builder.Property(t => t.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasConversion<int>();

        builder.Property(t => t.Priority)
            .HasColumnName("priority")
            .IsRequired()
            .HasConversion<int>();

        builder.Property(t => t.ProjectId).HasColumnName("project_id");
        builder.Property(t => t.AssignedUserId).HasColumnName("assigned_user_id");
        builder.Property(t => t.CreatedAt).HasColumnName("created_at");

        // Relationship: TaskItem -> Project (many tasks, one project)
        // ON DELETE CASCADE: deleting a project removes all of its tasks.
        // The ProjectsController only allows Admins to delete, so this is safe.
        builder.HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relationship: TaskItem -> User (many tasks, one assigned user; optional)
        // ON DELETE SET NULL: deleting a user does NOT delete their tasks — it
        // just unassigns them. This preserves the work history.
        builder.HasOne(t => t.AssignedUser)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Common access patterns: "tasks for project X" and "tasks for user Y".
        builder.HasIndex(t => t.ProjectId);
        builder.HasIndex(t => t.AssignedUserId);
    }
}
