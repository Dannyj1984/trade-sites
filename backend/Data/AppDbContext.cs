using Microsoft.EntityFrameworkCore;
using SharedBackend.Models;
using SharedBackend.Services;

namespace SharedBackend.Data;

public class AppDbContext : DbContext
{
    private readonly string _tenantId;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantService tenantService) : base(options)
    {
        _tenantId = tenantService.GetTenantId();
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<AppUser> Users { get; set; }
    public DbSet<SiteConfig> SiteConfigs { get; set; }
    public DbSet<MediaItem> MediaItems { get; set; }

    public override int SaveChanges()
    {
        ApplyTenantId();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTenantId();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyTenantId()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is ITenantEntity && e.State == EntityState.Added);

        foreach (var entry in entries)
        {
            ((ITenantEntity)entry.Entity).TenantId = _tenantId;
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Global Query Filter to enforce multi-tenancy
        modelBuilder.Entity<Product>().HasQueryFilter(p => p.TenantId == _tenantId);
        
        // SiteConfig: index on TenantId, no global filter (super admin needs access to all)
        modelBuilder.Entity<SiteConfig>()
            .HasIndex(s => s.TenantId)
            .IsUnique();

        // MediaItem: tenant-scoped with index
        modelBuilder.Entity<MediaItem>().HasQueryFilter(m => m.TenantId == _tenantId);
        modelBuilder.Entity<MediaItem>().HasIndex(m => m.TenantId);
    }
}
