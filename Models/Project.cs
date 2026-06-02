using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.Models;

// Purpose:     The "Project" entity stored in the `projects` table.
// Why it exists: A project groups many tasks together (1:N with TaskItem).
//               Description is optional so users can create lightweight projects fast.
// Pipeline role: Created / read / updated / deleted by ProjectsController via
//                ProjectService. The Tasks collection is a navigation property
//                — it stays empty unless the query calls .Include(p => p.Tasks).
public class Project
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: every task that belongs to this project.
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
