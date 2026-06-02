using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories;

// Purpose:     The "data access" contract for projects.
// Why it exists: Same rationale as IUserRepository — keeps EF Core out of
//               the Service layer.
// Pipeline role: Injected into ProjectService.
public interface IProjectRepository
{
    // Returns projects WITHOUT their tasks — used for the list endpoint
    // where we only need the count.
    Task<List<Project>> GetAllAsync();

    // Returns a single project WITHOUT tracking — used for the get-by-id
    // endpoint. The mapping to ProjectResponse computes TaskCount via the
    // service so the navigation collection isn't always pulled.
    Task<Project?> GetByIdAsync(Guid id);

    Task AddAsync(Project project);
    Task UpdateAsync(Project project);
    Task DeleteAsync(Project project);
}
