using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TaskManagementAPI.Data;
using TaskManagementAPI.Middleware;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;
using TaskManagementAPI.Services;

// ──────────────────────────────────────────────────────────────────────
//  TaskManagementAPI — composition root.
//
//  Program.cs is the ONE place where the whole app is wired together:
//  every DbContext registration, every service binding, every middleware
//  in the pipeline lives here. After this file is built, nothing else
//  in the project needs to know how the pieces fit together — that's
//  the entire point of Dependency Injection.
// ──────────────────────────────────────────────────────────────────────

var builder = WebApplication.CreateBuilder(args);

// ──────────────────── Configuration binding ────────────────────
// Strongly-typed view of the "JwtSettings" section in appsettings.json.
// Reading the secret/key through IOptions<JwtSettings> is far safer than
// scattering IConfiguration["Jwt:Key"] magic strings through the codebase.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

// ──────────────────── Database (EF Core + Npgsql) ────────────────────
// AddDbContext registers AppDbContext as a SCOPED service — one instance
// per HTTP request. That's the lifetime EF Core is designed for.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ──────────────────── Repository registrations ────────────────────
// AddScoped = "one instance per HTTP request". Repositories hold a
// reference to AppDbContext, so they MUST share its lifetime.
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// ──────────────────── Service registrations ────────────────────
// Same lifetime as the repositories they depend on.
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();

// ──────────────────── Authentication (JWT) ────────────────────
// "Bearer" is the default scheme name. Whenever a request comes in with
// an Authorization: Bearer <token> header, ASP.NET Core will use the
// configuration below to validate the token and populate HttpContext.User.
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()
                   ?? throw new InvalidOperationException("JwtSettings section is missing from configuration.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Each of these Validate* flags is a security control. Turning one
        // off is almost always wrong; the defaults match OWASP guidance.
        // "sub" is the JWT standard for the subject (user id) claim.
        // By default .NET renames it to ClaimTypes.NameIdentifier, which
        // makes User.FindFirst(ClaimTypes.NameIdentifier) and
        // User.FindFirst("sub") behave differently. We disable that
        // remap so the raw claim names survive — easier to reason about.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,         // reject expired tokens
            ValidateIssuerSigningKey = true, // reject tokens signed with a different key
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            // Tells [Authorize(Roles = "Admin")] which claim to read.
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = "name"
        };
    });

builder.Services.AddAuthorization();

// ──────────────────── CORS ────────────────────
// Browser frontends running on a different origin (e.g. http://localhost:4200)
// cannot call this API unless we explicitly allow their origin via CORS.
// The list of allowed origins is read from appsettings.json → Cors.AllowedOrigins
// so each environment can ship its own list without code changes.
//
// IMPORTANT: this project uses JWT in the Authorization header, so we do
// NOT call .AllowCredentials() — the browser only sends the header if the
// CORS check passes, and we don't need cookie support.
var corsSettings = builder.Configuration.GetSection("Cors").Get<CorsSettings>()
                   ?? new CorsSettings();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalDev", policy =>
        policy.WithOrigins(corsSettings.AllowedOrigins)
              .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
              .WithHeaders("Authorization", "Content-Type"));
});

// ──────────────────── MVC / JSON ────────────────────
// JsonStringEnumConverter makes the API serialize enums as "Pending"
// instead of 0. Friendlier for humans reading the JSON and for clients
// in dynamically-typed languages.
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// ──────────────────── Swagger / OpenAPI ────────────────────
// AddEndpointsApiExplorer + AddSwaggerGen produces the /swagger/v1/swagger.json
// document AND the UI. The security definition below adds the
// "Authorize" button so you can paste a Bearer token in Swagger UI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TaskManagementAPI",
        Version = "v1",
        Description = "A tutorial-style .NET 10 Web API for managing projects and tasks."
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter 'Bearer {your JWT}'",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };
    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});

var app = builder.Build();

// ──────────────────── Middleware pipeline ────────────────────
// Order matters. Each component wraps everything that follows.
// 1) Exception handling MUST be first so it can catch anything below.
// 2) Routing is added automatically by WebApplication, but we make
//    authentication and authorization explicit here for clarity.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// UseCors must run BEFORE UseAuthentication so the browser's anonymous
// preflight (OPTIONS) requests are answered with the right Access-Control
// headers before ASP.NET Core tries to validate a (non-existent) token.
app.UseCors("AllowLocalDev");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication(); // "Who are you?" — populates HttpContext.User.
app.UseAuthorization();  // "Are you allowed?" — runs [Authorize] checks.

app.MapControllers();

// ──────────────────── Startup tasks ────────────────────
// Apply any pending EF Core migrations on boot. In production you might
// prefer a separate "migrate" container that runs once, but for a
// single-instance tutorial app this is the simplest approach.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Seed a default Admin so the API is immediately usable. After the
    // first run this block is a no-op (ExistsByUsernameOrEmailAsync is
    // false), so it's safe to leave in.
    var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    if (!await userRepo.ExistsByUsernameOrEmailAsync("admin", "admin@taskmanagement.local"))
    {
        var admin = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            Email = "admin@taskmanagement.local",
            PasswordHash = AuthService.HashPassword("Admin@123"),
            Role = Roles.Admin,
            CreatedAt = DateTime.UtcNow
        };
        await userRepo.AddAsync(admin);
        // Surface the credentials once at startup so the developer can
        // see them in the terminal — this is dev-only convenience.
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogInformation("Seeded default admin: username=admin password=Admin@123 (change in production!)");
    }
}

app.Run();
