using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.Models;

// Purpose:     The "Task" entity stored in the `tasks` table.
// Why it's called TaskItem and not Task: the name "Task" would clash with
//               System.Threading.Tasks.Task and create constant import headaches.
//               "TaskItem" is the conventional .NET workaround.
//
// Why it exists: The unit of work a user assigns to themselves or someone else.
//               It belongs to exactly one Project and can optionally be assigned
//               to exactly one User. Status and Priority are enums (not strings)
//               so the database stores them as small integers.
// Pipeline role: Created / read / updated / deleted by TasksController via TaskService.
public class TaskItem
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Pending;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    // Foreign key to Project. The Fluent API in TaskItemConfiguration makes this
    // a real FK with ON DELETE CASCADE, so deleting a project removes its tasks.
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    // Optional assignment. ON DELETE SET NULL is configured in TaskItemConfiguration
    // so removing a user does not destroy their tasks — the tasks just become unassigned.
    public Guid? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
