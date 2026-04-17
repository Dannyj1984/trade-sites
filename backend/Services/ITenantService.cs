namespace SharedBackend.Services;

public interface ITenantService
{
    string GetTenantId();
    void SetTenantId(string tenantId);
}
