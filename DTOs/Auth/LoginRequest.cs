using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.Auth;

// Purpose:     The JSON body the client posts to /api/auth/login.
// Why it exists: Login only needs credentials — no email, no role. Keeping the
//               DTO minimal also means the login payload is never used to
//               accidentally mutate profile data.
// Pipeline role: Bound from the request body, passed to AuthService.LoginAsync.
public class LoginRequest
{
    [Required(ErrorMessage = "Username is required.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = string.Empty;
}
