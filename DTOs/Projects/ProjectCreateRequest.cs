using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.Projects;

// Purpose:     The JSON body for POST /api/projects.
// Why it exists: Separate from the Project entity so the API can evolve its
//               public contract independently of the database schema.
// Pipeline role: Bound from the request body in ProjectsController.Create, then
//                handed to ProjectService.CreateAsync.
public class ProjectCreateRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name must be 100 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description must be 500 characters or fewer.")]
    public string? Description { get; set; }
}
