using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Data.Configurations;

// Purpose:     Fluent API mapping for the User entity.
// Why it exists: Keeps database concerns (column names, indexes, constraints)
//               OUT of the model class. The model stays a clean POCO; everything
//               EF-specific lives in *Configuration classes like this one.
// Pipeline role: Discovered and applied at startup by AppDbContext
//                (ApplyConfigurationsFromAssembly). Runs once when the model
//                is built, then ignored on subsequent requests.
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // PostgreSQL convention: snake_case, plural table name.
        builder.ToTable("users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .HasColumnName("id");

        builder.Property(u => u.Username)
            .HasColumnName("username")
            .IsRequired()
            .HasMaxLength(50);

        // Database-level uniqueness. EF Core creates a unique index, not just
        // a check constraint — the database will REJECT duplicate usernames
        // even if two requests race past the application check.
        builder.HasIndex(u => u.Username).IsUnique();

        builder.Property(u => u.Email)
            .HasColumnName("email")
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.PasswordHash)
            .HasColumnName("password_hash")
            .IsRequired();

        builder.Property(u => u.Role)
            .HasColumnName("role")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(u => u.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();
    }
}
