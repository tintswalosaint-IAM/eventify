using EventifyApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EventifyApi.Data;

/// <summary>
/// EF Core DbContext — maps all entity classes to SQLite tables.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<EventProgram> Programs => Set<EventProgram>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<TemplateSectionDef> TemplateSectionDefs => Set<TemplateSectionDef>();
    public DbSet<ProgramSection> ProgramSections => Set<ProgramSection>();
    public DbSet<Media> Media => Set<Media>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User: unique email
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // EventProgram: unique slug (nullable — null until published)
        modelBuilder.Entity<EventProgram>()
            .HasIndex(p => p.Slug)
            .IsUnique();

        // EventProgram → User (many programs per user)
        modelBuilder.Entity<EventProgram>()
            .HasOne(p => p.User)
            .WithMany(u => u.Programs)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // EventProgram → Template
        modelBuilder.Entity<EventProgram>()
            .HasOne(p => p.Template)
            .WithMany()
            .HasForeignKey(p => p.TemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        // ProgramSection → EventProgram (cascade delete sections with program)
        modelBuilder.Entity<ProgramSection>()
            .HasOne(s => s.Program)
            .WithMany(p => p.Sections)
            .HasForeignKey(s => s.ProgramId)
            .OnDelete(DeleteBehavior.Cascade);

        // Media → EventProgram (cascade delete media with program)
        modelBuilder.Entity<Media>()
            .HasOne(m => m.Program)
            .WithMany(p => p.Media)
            .HasForeignKey(m => m.ProgramId)
            .OnDelete(DeleteBehavior.Cascade);

        // TemplateSectionDef → Template
        modelBuilder.Entity<TemplateSectionDef>()
            .HasOne(s => s.Template)
            .WithMany(t => t.SectionDefs)
            .HasForeignKey(s => s.TemplateId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
