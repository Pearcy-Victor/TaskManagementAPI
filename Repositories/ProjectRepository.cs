using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Data;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories;

// Purpose:     EF Core implementation of IProjectRepository.
// Pipeline role: Called by ProjectService.
public class ProjectRepository : IProjectRepository
{
    private readonly AppDbContext _db;

    public ProjectRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Project>> GetAllAsync()
    {
        // AsNoTracking: these are read-only responses, EF should not waste
        // memory building change trackers for them.
        // Include Tasks so the service can compute TaskCount without a second round-trip.
        return await _db.Projects
            .AsNoTracking()
            .Include(p => p.Tasks)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(Guid id)
    {
        return await _db.Projects
            .AsNoTracking()
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task AddAsync(Project project)
    {
        await _db.Projects.AddAsync(project);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Project project)
    {
        // Attach tells EF "this entity already exists" so it emits an UPDATE
        // instead of treating it as a new INSERT. Then we mark the fields
        // we want to change as Modified.
        _db.Projects.Attach(project);
        _db.Entry(project).State = EntityState.Modified;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Project project)
    {
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
    }
}
