using TaskManagementAPI.DTOs.Auth;

namespace TaskManagementAPI.Services;

// Purpose:     The "business logic" contract for authentication.
// Why it exists: Controllers MUST NOT hash passwords or sign JWTs — that's
//               what services are for. Keeping the contract as an interface
//               makes the controller testable (you can mock IAuthService in
//               a unit test without spinning up a database).
// Pipeline role: Injected into AuthController.
public interface IAuthService
{
    // Returns null if the username/email is already taken.
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);

    // Returns null if the credentials are wrong.
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}
