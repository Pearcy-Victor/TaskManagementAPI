using TaskManagementAPI.DTOs.Tasks;

namespace TaskManagementAPI.Services;

// Purpose:     The business contract for tasks.
// Why it exists: Validates the parent project exists, applies assignment
//               rules, and handles entity↔DTO conversion.
// Pipeline role: Injected into TasksController.
public interface ITaskService
{
    Task<List<TaskResponse>> GetAllAsync(Guid? projectId = null, Guid? assignedUserId = null);
    Task<TaskResponse?> GetByIdAsync(Guid id);

    // Returns null when the referenced ProjectId doesn't exist. The
    // controller turns that into a 404.
    Task<TaskResponse?> CreateAsync(TaskCreateRequest request);

    // Returns null when the task doesn't exist. The controller turns that
    // into a 404.
    Task<TaskResponse?> UpdateAsync(Guid id, TaskUpdateRequest request);
    Task<bool> DeleteAsync(Guid id);
}
