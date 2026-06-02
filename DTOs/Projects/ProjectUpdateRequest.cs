using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.Projects;

// Purpose:     The JSON body for PUT /api/projects/{id}.
// Why it exists: Same shape as ProjectCreateRequest today, but separating them
//               means we can later make some fields read-only on update without
//               breaking the create endpoint.
// Pipeline role: Bound from the request body in ProjectsController.Update, then
//                handed to ProjectService.UpdateAsync.
public class ProjectUpdateRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name must be 100 characters or fewer.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description must be 500 characters or fewer.")]
    public string? Description { get; set; }
}
