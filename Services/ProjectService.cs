using TaskManagementAPI.DTOs.Projects;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;

namespace TaskManagementAPI.Services;

// Purpose:     The concrete project service.
// Pipeline role: Injected into ProjectsController. Delegates persistence to
//                IProjectRepository; never touches AppDbContext directly.
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly ILogger<ProjectService> _logger;

    public ProjectService(IProjectRepository projectRepository, ILogger<ProjectService> logger)
    {
        _projectRepository = projectRepository;
        _logger = logger;
    }

    public async Task<List<ProjectResponse>> GetAllAsync()
    {
        var projects = await _projectRepository.GetAllAsync();
        return projects.Select(ToResponse).ToList();
    }

    public async Task<ProjectResponse?> GetByIdAsync(Guid id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        return project is null ? null : ToResponse(project);
    }

    public async Task<ProjectResponse> CreateAsync(ProjectCreateRequest request)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };

        await _projectRepository.AddAsync(project);

        // Per the spec: log project creation.
        _logger.LogInformation("Project created: {ProjectId} '{Name}'", project.Id, project.Name);

        return ToResponse(project);
    }

    public async Task<ProjectResponse?> UpdateAsync(Guid id, ProjectUpdateRequest request)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null) return null;

        project.Name = request.Name;
        project.Description = request.Description;
        await _projectRepository.UpdateAsync(project);

        return ToResponse(project);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null) return false;

        await _projectRepository.DeleteAsync(project);
        // The cascade rule on tasks (TaskItemConfiguration) means EF will
        // emit a single DELETE for projects and N DELETEs for the related
        // tasks — all in one transaction.
        return true;
    }

    // Entity → DTO mapping kept here so the controller never sees the
    // entity and the PasswordHash-style fields can never leak by accident.
    private static ProjectResponse ToResponse(Project p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        CreatedAt = p.CreatedAt,
        TaskCount = p.Tasks?.Count ?? 0
    };
}
