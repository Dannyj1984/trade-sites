namespace SharedBackend.Models;

public enum UserRole
{
    SuperAdmin,
    TenantAdmin
}

public class AppUser
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    
    // Null for SuperAdmins (global), populated for TenantAdmins
    public string? TenantId { get; set; }
}
