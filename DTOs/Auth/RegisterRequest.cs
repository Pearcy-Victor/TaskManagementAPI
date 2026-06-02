using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.Auth;

// Purpose:     The JSON body the client posts to /api/auth/register.
// Why it exists: DTOs are the contract between the API and its callers. We deliberately
//               do NOT accept a User entity directly — that would let a malicious client
//               set fields like Role = "Admin". DTOs cap the surface area to what the
//               operation actually needs.
// Pipeline role: Bound from the request body by AuthController, then passed to
//                AuthService.RegisterAsync. DataAnnotations below drive automatic
//                400 Bad Request responses before the service is even called.
public class RegisterRequest
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be 3-50 characters.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Email format is invalid.")]
    [StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
    public string Password { get; set; } = string.Empty;
}
