using TaskManagementAPI.DTOs.Tasks;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;

namespace TaskManagementAPI.Services;

// Purpose:     The concrete task service.
// Why it exists: Owns the rules around "can a task reference a project? an
//               assignee?" and the logging requirements from the spec.
// Pipeline role: Injected into TasksController.
public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(
        ITaskRepository taskRepository,
        IProjectRepository projectRepository,
        ILogger<TaskService> logger)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _logger = logger;
    }

    public async Task<List<TaskResponse>> GetAllAsync(Guid? projectId = null, Guid? assignedUserId = null)
    {
        var tasks = await _taskRepository.GetAllAsync(projectId, assignedUserId);
        return tasks.Select(ToResponse).ToList();
    }

    public async Task<TaskResponse?> GetByIdAsync(Guid id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        return task is null ? null : ToResponse(task);
    }

    public async Task<TaskResponse?> CreateAsync(TaskCreateRequest request)
    {
        // Foreign-key sanity check. EF Core would fail the INSERT anyway,
        // but checking first lets us return a clean 404 instead of a 500
        // and lets us log the intent.
        var project = await _projectRepository.GetByIdAsync(request.ProjectId);
        if (project is null) return null;

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Status = request.Status,
            Priority = request.Priority,
            ProjectId = request.ProjectId,
            AssignedUserId = request.AssignedUserId,
            CreatedAt = DateTime.UtcNow
        };

        await _taskRepository.AddAsync(task);

        // Per the spec: log task creation.
        _logger.LogInformation("Task created: {TaskId} '{Title}' (project: {ProjectId})",
            task.Id, task.Title, task.ProjectId);

        // Refetch so AssignedUser is populated for the response (the Add call
        // returns the task in its "Added" state without the navigation property).
        var created = await _taskRepository.GetByIdAsync(task.Id);
        return ToResponse(created!);
    }

    public async Task<TaskResponse?> UpdateAsync(Guid id, TaskUpdateRequest request)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return null;

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.AssignedUserId = request.AssignedUserId;
        await _taskRepository.UpdateAsync(task);

        // Per the spec: log task updates.
        _logger.LogInformation("Task updated: {TaskId}", task.Id);

        // Refetch so AssignedUser is populated for the response.
        var updated = await _taskRepository.GetByIdAsync(id);
        return ToResponse(updated!);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return false;

        await _taskRepository.DeleteAsync(task);
        return true;
    }

    private static TaskResponse ToResponse(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Status = t.Status,
        Priority = t.Priority,
        ProjectId = t.ProjectId,
        AssignedUserId = t.AssignedUserId,
        AssignedUsername = t.AssignedUser?.Username,
        CreatedAt = t.CreatedAt
    };
}
