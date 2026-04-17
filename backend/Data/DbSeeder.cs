using SharedBackend.Models;
using DotNetEnv;
using System.Text.Json;

namespace SharedBackend.Data;

public static class DbSeeder
{
    public static void SeedSuperAdmin(AppDbContext context)
    {
        // Ensure Database is created
        context.Database.EnsureCreated();

        // Check if any SuperAdmin exists
        if (!context.Users.Any(u => u.Role == UserRole.SuperAdmin))
        {
            var email = Env.GetString("SUPERADMIN_EMAIL");
            var password = Env.GetString("SUPERADMIN_PASSWORD");

            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password))
            {
                var superAdmin = new AppUser
                {
                    Email = email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                    Role = UserRole.SuperAdmin,
                    TenantId = null
                };

                context.Users.Add(superAdmin);
                context.SaveChanges();
            }
        }
    }

    public static void SeedSiteConfigs(AppDbContext context, IWebHostEnvironment env)
    {
        // Seeds from static JSON files if not already in DB
        var tenantFiles = new Dictionary<string, string>
        {
            { "clientA.com",                    "clientA.json"  },
            { "clientB.com",                    "clientB.json"  },
            { "napoli.com",                     "napoli.json"   },
            { "cheshirebowelclinic.co.uk",      "clinic.json"   },
            { "struct.com",                     "struct.json"   },
        };

        // Look for config files relative to the content root
        var configDir = Path.Combine(env.ContentRootPath, "SeedConfigs");

        foreach (var (tenantId, fileName) in tenantFiles)
        {
            if (context.SiteConfigs.Any(s => s.TenantId == tenantId))
                continue; // Already seeded

            var filePath = Path.Combine(configDir, fileName);
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"[Seeder] Skipping {tenantId}: file not found at {filePath}");
                continue;
            }

            var rawJson = File.ReadAllText(filePath);

            // Validate it's valid JSON
            try { JsonDocument.Parse(rawJson); }
            catch { Console.WriteLine($"[Seeder] Skipping {tenantId}: invalid JSON"); continue; }

            context.SiteConfigs.Add(new SiteConfig
            {
                TenantId = tenantId,
                ConfigJson = rawJson,
                UpdatedAt = DateTime.UtcNow
            });

            Console.WriteLine($"[Seeder] Seeded config for {tenantId}");
        }

        context.SaveChanges();
    }
}
