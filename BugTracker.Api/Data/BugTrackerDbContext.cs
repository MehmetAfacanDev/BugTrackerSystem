using BugTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Api.Data;

public class BugTrackerDbContext : DbContext
{
    public BugTrackerDbContext(DbContextOptions<BugTrackerDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Release> Releases => Set<Release>();
    public DbSet<Bug> Bugs => Set<Bug>();
    public DbSet<BugComment> BugComments => Set<BugComment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed tarihi sabit olmalı, yoksa her migration değişir
        var baslangic = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<Role>(e =>
        {
            e.Property(r => r.Name).HasMaxLength(50);
            e.HasData(
                new Role { Id = 1, Name = Entities.Roles.Tester, Description = "Hata kaydeden test uzmanı", CreatedAt = baslangic },
                new Role { Id = 2, Name = Entities.Roles.Developer, Description = "Hatayı çözen geliştirici", CreatedAt = baslangic },
                new Role { Id = 3, Name = Entities.Roles.Admin, Description = "Proje, sürüm ve kullanıcı yöneticisi", CreatedAt = baslangic });
        });

        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.FullName).HasMaxLength(100);
            e.Property(u => u.Email).HasMaxLength(150);
            e.HasIndex(u => u.Email).IsUnique();
            e.HasOne(u => u.Role).WithMany().OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Project>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(100);
            e.Property(p => p.Code).HasMaxLength(10);
            e.HasIndex(p => p.Code).IsUnique();
        });

        modelBuilder.Entity<Release>(e =>
        {
            e.Property(r => r.Version).HasMaxLength(20);
            e.Property(r => r.Notes).HasMaxLength(1000);
            e.HasIndex(r => new { r.ProjectId, r.Version }).IsUnique(); // Aynı projede aynı sürüm iki kez açılamaz
            e.HasOne(r => r.Project).WithMany(p => p.Releases).HasForeignKey(r => r.ProjectId);
        });

        modelBuilder.Entity<Bug>(e =>
        {
            e.Property(b => b.Title).HasMaxLength(150);
            e.Property(b => b.Description).HasMaxLength(2000);
            e.Property(b => b.StepsToReproduce).HasMaxLength(2000);
            e.Property(b => b.Environment).HasMaxLength(100);
            e.Property(b => b.Severity).HasMaxLength(20);
            e.Property(b => b.Status).HasMaxLength(20);
            e.HasIndex(b => b.Status);

            e.HasOne(b => b.Project).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.FoundInRelease).WithMany().HasForeignKey(b => b.FoundInReleaseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.FixedInRelease).WithMany().HasForeignKey(b => b.FixedInReleaseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.Reporter).WithMany().HasForeignKey(b => b.ReporterId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.Assignee).WithMany().HasForeignKey(b => b.AssigneeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BugComment>(e =>
        {
            e.Property(c => c.Text).HasMaxLength(2000);
            e.Property(c => c.Type).HasMaxLength(20);
            e.HasOne(c => c.Bug).WithMany(b => b.Comments).HasForeignKey(c => c.BugId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Author).WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
