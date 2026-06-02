using Microsoft.EntityFrameworkCore;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Data;

// Purpose:     The single gateway to the PostgreSQL database for the entire app.
// Why it exists: EF Core's DbContext is the unit-of-work + change-tracker.
//               Every Repository constructor takes an instance of this class
//               and uses its DbSet<T> properties to query/save. Centralising
//               the schema knowledge here means the rest of the app is
//               database-agnostic at compile time (only Program.cs knows we're
//               using Npgsql).
// Pipeline role: Registered as a SCOPED service in Program.cs (one instance per
//                HTTP request, which is exactly how EF Core is designed to work).
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSet<T> is a queryable + addable + removable handle to the table for T.
    // Repositories never construct these themselves — they receive the context
    // via constructor injection and access these properties.
    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every class in this assembly that implements
        // IEntityTypeConfiguration<T> and applies it. This is how we keep
        // entity mapping out of the entity classes themselves.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
