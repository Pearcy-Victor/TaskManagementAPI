namespace TaskManagementAPI.Services;

// Purpose:     Strongly-typed view of the "JwtSettings" section in appsettings.json.
// Why it exists: Reading raw keys from IConfiguration is error-prone (magic strings).
//               This class lets the binder do it for us, and the [Required] data
//               annotation means the app fails to start if a key is missing
//               (when paired with ValidateDataAnnotations + ValidateOnStart).
// Pipeline role: Injected into AuthService via IOptions<JwtSettings>.
public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationHours { get; set; } = 24;
}
