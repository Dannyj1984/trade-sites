using System.Linq;
using global::SharedBackend.Services;

namespace SharedBackend.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
    {
        // Check for X-Tenant-Id header first (good for testing/proxies)
        var tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        
        if (string.IsNullOrEmpty(tenantId))
        {
            tenantId = context.Request.Host.Host;
        }
        
        // Quick normalization
        if (tenantId.StartsWith("www."))
        {
            tenantId = tenantId.Substring(4);
        }

        tenantService.SetTenantId(tenantId);
        
        await _next(context);
    }
}
