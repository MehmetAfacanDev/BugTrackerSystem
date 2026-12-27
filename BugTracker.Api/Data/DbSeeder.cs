using BugTracker.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace BugTracker.Api.Data;

// Demo verisi: her role bir hesap ve örnek bir proje (yalnızca tablo boşsa)
public static class DbSeeder
{
    public static async Task SeedAsync(BugTrackerDbContext db, IConfiguration config)
    {
        if (!config.GetValue<bool>("Seed:DemoData") || await db.Users.AnyAsync())
            return;

        var hash = BCrypt.Net.BCrypt.HashPassword(config["Seed:Password"]!, workFactor: 11);
        db.Users.AddRange(
            new User { FullName = "Ayşe Admin", Email = "admin@demo.com", PasswordHash = hash, RoleId = 3 },
            new User { FullName = "Deniz Geliştirici", Email = "developer@demo.com", PasswordHash = hash, RoleId = 2 },
            new User { FullName = "Tolga Testçi", Email = "tester@demo.com", PasswordHash = hash, RoleId = 1 });

        db.Projects.Add(new Project
        {
            Name = "E-Ticaret Web Sitesi",
            Code = "WEB",
            Releases =
            {
                new Release { Version = "1.0.0", Notes = "İlk yayın" },
                new Release { Version = "1.1.0", Notes = "Hata düzeltmeleri" }
            }
        });

        await db.SaveChangesAsync();
    }
}
