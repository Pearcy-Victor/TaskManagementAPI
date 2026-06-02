namespace TaskManagementAPI.Services;

// Purpose:     Strongly-typed view of the "Cors" section in appsettings.json.
// Why it exists: Mirrors the JwtSettings pattern — reads AllowedOrigins
//               into a real C# array, so the CORS registration in
//               Program.cs doesn't have to fish through magic strings.
//               An empty array is the SAFE default: if the section is
//               missing, no origin is allowed and the browser will
//               block every request.
// Pipeline role: Read once during service registration in Program.cs.
public class CorsSettings
{
    public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
}
