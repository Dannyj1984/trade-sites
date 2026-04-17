namespace SharedBackend.Services;

public class TenantService : ITenantService
{
    private string _tenantId = string.Empty;

    public string GetTenantId() => _tenantId;

    public void SetTenantId(string tenantId)
    {
        _tenantId = tenantId;
    }
}
