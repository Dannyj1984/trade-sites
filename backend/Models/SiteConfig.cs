namespace SharedBackend.Models;

public class SiteConfig
{
    public int Id { get; set; }
    public string TenantId { get; set; } = string.Empty;
    public string ConfigJson { get; set; } = "{}";
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
