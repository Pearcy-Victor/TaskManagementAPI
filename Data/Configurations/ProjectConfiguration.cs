using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Data.Configurations;

// Purpose:     Fluent API mapping for the Project entity.
// Why it exists: Same separation-of-concerns rationale as UserConfiguration.
// Pipeline role: Discovered at startup by AppDbContext.
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");

        builder.Property(p => p.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Description)
            .HasColumnName("description")
            .HasMaxLength(500);

        builder.Property(p => p.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        // Index makes "list all projects ordered by created_at" cheap.
        builder.HasIndex(p => p.CreatedAt);
    }
}
