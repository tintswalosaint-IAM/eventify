// EF Core DbContext — maps our models to SQLite tables
using Eventify.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Eventify.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Models.Program> Programs => Set<Models.Program>();
    public DbSet<ProgramSection> ProgramSections => Set<ProgramSection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Unique email per user
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Unique slug per published program
        modelBuilder.Entity<Models.Program>()
            .HasIndex(p => p.Slug)
            .IsUnique();

        // Sections are deleted when their program is deleted
        modelBuilder.Entity<ProgramSection>()
            .HasOne(s => s.Program)
            .WithMany(p => p.Sections)
            .HasForeignKey(s => s.ProgramId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
