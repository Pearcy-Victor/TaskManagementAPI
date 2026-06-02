using System.ComponentModel.DataAnnotations;
using TaskManagementAPI.Models;
// Disambiguates between our TaskStatus and System.Threading.Tasks.TaskStatus
// (the latter is implicitly in scope via ImplicitUsings).
using TaskStatus = TaskManagementAPI.Models.TaskStatus;
using TaskPriority = TaskManagementAPI.Models.TaskPriority;

namespace TaskManagementAPI.DTOs.Tasks;

// Purpose:     The JSON body for POST /api/tasks.
// Why it exists: Status and Priority are enums, so System.Text.Json deserializes
//               them as integers (0,1,2) OR the string name ("Pending", "Low") —
//               the JsonStringEnumConverter set in Program.cs enables the string
//               form, which is friendlier in Swagger.
// Pipeline role: Bound from the request body in TasksController.Create.
public class TaskCreateRequest
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title must be 200 characters or fewer.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description must be 1000 characters or fewer.")]
    public string? Description { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Pending;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [Required(ErrorMessage = "ProjectId is required.")]
    public Guid ProjectId { get; set; }

    // Optional. If null the task is unassigned.
    public Guid? AssignedUserId { get; set; }
}
