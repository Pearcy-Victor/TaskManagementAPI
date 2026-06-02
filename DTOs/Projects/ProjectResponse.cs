namespace TaskManagementAPI.DTOs.Projects;

// Purpose:     The JSON returned by every /api/projects endpoint.
// Why it exists: Never expose the Project entity directly — it carries a
//               navigation collection and infrastructure concerns. We also
//               project a small `TaskCount` so the UI doesn't have to make a
//               second request to show "3 tasks".
// Pipeline role: Constructed by ProjectService when it maps Project → DTO.
public class ProjectResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TaskCount { get; set; }
}
