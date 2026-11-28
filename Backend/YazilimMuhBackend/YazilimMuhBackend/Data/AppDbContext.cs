using Microsoft.EntityFrameworkCore;
using YazilimMuhBackend.Models;

namespace YazilimMuhBackend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<AcademicEvent> AcademicEvents => Set<AcademicEvent>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => c.Name).IsUnique();
            entity.HasIndex(c => c.Slug).IsUnique();
        });

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.HasOne(a => a.Category)
                  .WithMany(c => c.Announcements)
                  .HasForeignKey(a => a.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasIndex(c => c.Code).IsUnique();
        });
    }
}