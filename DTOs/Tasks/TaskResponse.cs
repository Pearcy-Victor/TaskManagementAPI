using TaskManagementAPI.Models;
using TaskStatus = TaskManagementAPI.Models.TaskStatus;
using TaskPriority = TaskManagementAPI.Models.TaskPriority;

namespace TaskManagementAPI.DTOs.Tasks;

// Purpose:     The JSON returned by every /api/tasks endpoint.
// Why it exists: Includes a denormalized `AssignedUsername` so the UI can show
//               "Assigned to: alice" without doing a second lookup. Status and
//               Priority are serialized as their C# enum names ("Pending", "High")
//               thanks to the JsonStringEnumConverter registered in Program.cs.
// Pipeline role: Constructed by TaskService when it maps TaskItem → DTO.
public class TaskResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public Guid ProjectId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public string? AssignedUsername { get; set; }
    public DateTime CreatedAt { get; set; }
}
