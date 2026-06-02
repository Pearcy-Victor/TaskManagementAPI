using System.ComponentModel.DataAnnotations;
using TaskManagementAPI.Models;
using TaskStatus = TaskManagementAPI.Models.TaskStatus;
using TaskPriority = TaskManagementAPI.Models.TaskPriority;

namespace TaskManagementAPI.DTOs.Tasks;

// Purpose:     The JSON body for PUT /api/tasks/{id}.
// Why it exists: PUT replaces the whole resource, so every editable field is
//               required (Title) or defaulted (Status, Priority). ProjectId is
//               omitted intentionally — moving a task between projects is a
//               separate operation in a real app; here we keep it simple.
// Pipeline role: Bound from the request body in TasksController.Update.
public class TaskUpdateRequest
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title must be 200 characters or fewer.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Description must be 1000 characters or fewer.")]
    public string? Description { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Pending;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public Guid? AssignedUserId { get; set; }
}
