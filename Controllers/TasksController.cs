using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs.Tasks;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers;

// Purpose:     The HTTP surface for /api/tasks/*.
// Why it exists: Same pattern as ProjectsController — thin HTTP layer
//               delegating to ITaskService. The interesting twist is the
//               optional ?projectId and ?assignedUserId query parameters
//               on the list endpoint, handled below.
// Pipeline role: Mapped by app.MapControllers().
[ApiController]
[Route("api/tasks")]
[Authorize] // every action below requires a valid JWT
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Get all tasks, optionally filtered by project and/or assigned user.
    /// </summary>
    /// <remarks>
    /// Query params: projectId (guid, optional), assignedUserId (guid, optional).
    /// Response 200: List&lt;TaskResponse&gt;.
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(List<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? projectId,
        [FromQuery] Guid? assignedUserId)
    {
        var tasks = await _taskService.GetAllAsync(projectId, assignedUserId);
        return Ok(tasks);
    }

    /// <summary>
    /// Get a single task by id.
    /// </summary>
    /// <remarks>Response 200: TaskResponse. Response 404: not found.</remarks>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task is null)
            return NotFound(new { message = $"Task with id {id} was not found." });

        return Ok(task);
    }

    /// <summary>
    /// Create a new task (any authenticated user).
    /// </summary>
    /// <remarks>
    /// Response 201: TaskResponse.
    /// Response 400: invalid payload.
    /// Response 404: the referenced ProjectId does not exist.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create([FromBody] TaskCreateRequest request)
    {
        var task = await _taskService.CreateAsync(request);
        if (task is null)
            return NotFound(new { message = $"Project with id {request.ProjectId} was not found." });

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    /// <summary>
    /// Update an existing task (any authenticated user).
    /// </summary>
    /// <remarks>Response 200: TaskResponse. Response 404: not found.</remarks>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] TaskUpdateRequest request)
    {
        var task = await _taskService.UpdateAsync(id, request);
        if (task is null)
            return NotFound(new { message = $"Task with id {id} was not found." });

        return Ok(task);
    }

    /// <summary>
    /// Delete a task (any authenticated user).
    /// </summary>
    /// <remarks>Response 200: deleted. Response 404: not found.</remarks>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _taskService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Task with id {id} was not found." });

        return Ok(new { message = "Task deleted successfully." });
    }
}
