using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.Models;

// Purpose:     The "User" entity stored in the `users` table.
// Why it exists: This is a plain POCO (Plain Old CLR Object). EF Core will read the
//               [Key] and navigation properties and turn them into SQL via the
//               AppDbContext + UserConfiguration. The PasswordHash is *never* the
//               raw password — AuthService hashes it with PBKDF2 before saving.
// Pipeline role: Created by the AuthController (register), read by AuthService and
//                TaskService. NEVER returned directly to API clients — services map
//                it to DTOs so the password hash never leaks.
public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    // Stores one of Models.Roles.Admin / Models.Roles.User.
    [Required, MaxLength(20)]
    public string Role { get; set; } = Roles.User;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: every task this user is assigned to.
    // EF Core will populate this when you call .Include(u => u.AssignedTasks).
    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
}
