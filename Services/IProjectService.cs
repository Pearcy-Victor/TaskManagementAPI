using TaskManagementAPI.DTOs.Projects;

namespace TaskManagementAPI.Services;

// Purpose:     The business contract for projects.
// Why it exists: Controllers map HTTP ↔ DTO; services enforce rules. Putting
//               the "project with this name already exists" check, the logging,
//               and the entity↔DTO mapping in one place keeps the controller
//               from knowing about Entities at all.
// Pipeline role: Injected into ProjectsController.
public interface IProjectService
{
    Task<List<ProjectResponse>> GetAllAsync();
    Task<ProjectResponse?> GetByIdAsync(Guid id);
    Task<ProjectResponse> CreateAsync(ProjectCreateRequest request);
    Task<ProjectResponse?> UpdateAsync(Guid id, ProjectUpdateRequest request);
    Task<bool> DeleteAsync(Guid id);
}
