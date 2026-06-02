using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories;

// Purpose:     The "data access" contract for users.
// Why it exists: Hides EF Core behind a plain C# interface so the Service layer
//               never imports Microsoft.EntityFrameworkCore. That separation is
//               the entire point of the Repository Pattern — you could swap EF
//               for Dapper, raw SQL, or an in-memory fake for unit tests
//               without touching the service code.
// Pipeline role: Injected into AuthService. Service never calls AppDbContext
//                directly; it goes through this interface.
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);

    // Returns true if a user with this username OR email already exists.
    // Used by AuthService.Register to give a clean 400 response before insert.
    Task<bool> ExistsByUsernameOrEmailAsync(string username, string email);

    Task AddAsync(User user);
}
