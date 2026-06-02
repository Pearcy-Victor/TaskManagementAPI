using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TaskManagementAPI.DTOs.Auth;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;

namespace TaskManagementAPI.Services;

// Purpose:     The concrete authentication service.
// Why it exists: Holds ALL the "what does it mean to register or log in" logic:
//               duplicate detection, password hashing/verification, and JWT
//               issuance. Controllers stay thin (just HTTP plumbing).
// Pipeline role: Injected into AuthController. Stateless — every method can
//                safely run concurrently across requests.
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtSettings _jwtSettings;
    private readonly ILogger<AuthService> _logger;

    // PBKDF2 iteration count. OWASP currently recommends ≥ 600,000 for SHA-256;
    // we use 100,000 here to keep login snappy in development. Bump this in
    // production.
    private const int Pbkdf2Iterations = 100_000;
    private const int SaltSizeBytes = 16;
    private const int HashSizeBytes = 32;

    public AuthService(
        IUserRepository userRepository,
        IOptions<JwtSettings> jwtSettings,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _jwtSettings = jwtSettings.Value;
        _logger = logger;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        // 1) Reject duplicates BEFORE we even hash the password — saves CPU
        //    and gives the client a clear 400 instead of a 500 from a
        //    unique-index violation deep inside Npgsql.
        if (await _userRepository.ExistsByUsernameOrEmailAsync(request.Username, request.Email))
        {
            return null;
        }

        // 2) Build a User entity. The new user is always Role=User; promoting
        //    to Admin is a manual DB operation (or a future /api/users/{id}/role
        //    endpoint owned by an admin).
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password),
            Role = Roles.User,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);

        _logger.LogInformation("New user registered: {Username} ({Role})", user.Username, user.Role);

        return new AuthResponse
        {
            Token = GenerateToken(user),
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        // Same path for "user not found" and "wrong password" — that way an
        // attacker can't enumerate usernames.
        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for username: {Username}", request.Username);
            return null;
        }

        _logger.LogInformation("User logged in: {Username} ({Role})", user.Username, user.Role);

        return new AuthResponse
        {
            Token = GenerateToken(user),
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role
        };
    }

    // ───────────────────────── password hashing ─────────────────────────

    // PBKDF2 (Password-Based Key Derivation Function 2) is built into .NET
    // — no third-party crypto library needed. We store the salt alongside
    // the hash as "base64(salt).base64(hash)" so the salt is unique per user.
    // Marked public so the startup seeder in Program.cs can hash the
    // initial admin password without duplicating the algorithm.
    public static string HashPassword(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password: password,
            salt: salt,
            iterations: Pbkdf2Iterations,
            hashAlgorithm: HashAlgorithmName.SHA256,
            outputLength: HashSizeBytes);
        return $"{Convert.ToBase64String(salt)}{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string stored)
    {
        // Layout is salt(16 bytes) || hash(32 bytes) packed as base64 strings
        // back-to-back. Splitting at the right boundary requires knowing the
        // sizes — that's why SaltSizeBytes and HashSizeBytes are constants.
        // We use Convert.FromBase64CharArray lengths rather than string splitting
        // to keep the implementation foolproof.
        // The full stored payload is base64(salt) + base64(hash) — decode the
        // first SaltSizeBytes*4/3 chars as the salt.
        if (string.IsNullOrEmpty(stored)) return false;

        int saltBase64Length = ((SaltSizeBytes + 2) / 3) * 4; // ceiling to next multiple of 4

        if (stored.Length < saltBase64Length) return false;

        string saltBase64 = stored[..saltBase64Length];
        string hashBase64 = stored[saltBase64Length..];

        try
        {
            byte[] salt = Convert.FromBase64String(saltBase64);
            byte[] expected = Convert.FromBase64String(hashBase64);
            byte[] test = Rfc2898DeriveBytes.Pbkdf2(
                password: password,
                salt: salt,
                iterations: Pbkdf2Iterations,
                hashAlgorithm: HashAlgorithmName.SHA256,
                outputLength: HashSizeBytes);
            // Constant-time comparison: prevents timing attacks that could
            // otherwise reveal how many leading bytes match.
            return CryptographicOperations.FixedTimeEquals(test, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    // ───────────────────────── JWT issuance ─────────────────────────

    private string GenerateToken(User user)
    {
        var claims = new[]
        {
            // "sub" is the standard JWT subject claim — we put the user id there.
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, user.Username),
            // ClaimTypes.Role is what [Authorize(Roles="Admin")] looks for.
            new Claim(ClaimTypes.Role, user.Role),
            // "jti" is a unique token id — useful if you ever want to revoke
            // a specific token (you'd store issued jti's in a deny-list).
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // HS256 = HMAC SHA-256. Symmetric: the same key signs AND validates.
        // Fine for a single-service API. For multi-service setups, switch to
        // RS256 with a public/private key pair.
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddHours(_jwtSettings.ExpirationHours),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
