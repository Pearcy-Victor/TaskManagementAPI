using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories;

// Purpose:     The "data access" contract for tasks.
// Why it exists: Same pattern as the other repositories.
// Pipeline role: Injected into TaskService.
public interface ITaskRepository
{
    // Optional filters: passing null returns "all".
    Task<List<TaskItem>> GetAllAsync(Guid? projectId = null, Guid? assignedUserId = null);
    Task<TaskItem?> GetByIdAsync(Guid id);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
}
