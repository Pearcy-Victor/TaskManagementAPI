namespace TaskManagementAPI.DTOs.Auth;

// Purpose:     The JSON returned by /api/auth/register and /api/auth/login.
// Why it exists: Clients need the JWT *and* a snapshot of who they are logged in
//               as. The token is what they put in the Authorization: Bearer header
//               for every subsequent call.
// Pipeline role: Constructed by AuthService and serialized to JSON by ASP.NET Core.
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
