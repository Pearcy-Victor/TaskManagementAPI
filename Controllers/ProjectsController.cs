using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs.Projects;
using TaskManagementAPI.Models;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers;

// Purpose:     The HTTP surface for /api/projects/*.
// Why it exists: One controller per resource. Authorize rules are declared
//               at the class level (every action requires an authenticated
//               user) and the delete endpoint tightens to Admin-only.
// Pipeline role: Mapped by app.MapControllers().
[ApiController]
[Route("api/projects")]
[Authorize] // every action below requires a valid JWT
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>
    /// Get all projects (any authenticated user).
    /// </summary>
    /// <remarks>Response 200: List&lt;ProjectResponse&gt;.</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _projectService.GetAllAsync();
        return Ok(projects);
    }

    /// <summary>
    /// Get a single project by id.
    /// </summary>
    /// <remarks>Response 200: ProjectResponse. Response 404: not found.</remarks>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var project = await _projectService.GetByIdAsync(id);
        if (project is null)
            return NotFound(new { message = $"Project with id {id} was not found." });

        return Ok(project);
    }

    /// <summary>
    /// Create a new project (any authenticated user).
    /// </summary>
    /// <remarks>Response 201: ProjectResponse. Response 400: invalid payload.</remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] ProjectCreateRequest request)
    {
        var project = await _projectService.CreateAsync(request);
        // 201 Created + Location header pointing at the new resource.
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    /// <summary>
    /// Update an existing project (any authenticated user).
    /// </summary>
    /// <remarks>Response 200: ProjectResponse. Response 404: not found.</remarks>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProjectResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] ProjectUpdateRequest request)
    {
        var project = await _projectService.UpdateAsync(id, request);
        if (project is null)
            return NotFound(new { message = $"Project with id {id} was not found." });

        return Ok(project);
    }

    /// <summary>
    /// Delete a project (Admin role only).
    /// </summary>
    /// <remarks>
    /// Response 200: project deleted.
    /// Response 401: missing/invalid token.
    /// Response 403: token is valid but caller is not an Admin.
    /// Response 404: project not found.
    /// </remarks>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _projectService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = $"Project with id {id} was not found." });

        return Ok(new { message = "Project deleted successfully." });
    }
}
