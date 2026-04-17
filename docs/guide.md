This is a structured **Multi-Tenant Architecture Guide** designed for your IDE. It focuses on transitioning your current "one-folder-per-site" manual approach into a scalable, high-density system using **.NET (Native AOT)** and **Nuxt (Static)**.

Save this as `ARCHITECTURE.md` in your project root.

---

# Multi-Tenant SaaS Architecture Guide (Nuxt + .NET)

## 1. High-Level Strategy
To scale to 50+ clients on a single Lightsail instance while staying within a 4GB/8GB RAM budget:
* **Frontend:** Move from SSR (Node.js processes) to **SSG (Static Site Generation)**. Serve via Nginx.
* **Backend:** Use **One Shared .NET API** for all clients. Distinguish clients via `Host` headers.
* **Database:** **Single Database Instance**. Every table includes a `TenantId` (Guid/String).

---

## 2. Infrastructure (The "Global" Layer)
Stop manually editing `nginx.conf`. Use a Reverse Proxy that supports Service Discovery or a GUI.

### Recommended: Nginx Proxy Manager (NPM)
Replace your current `global-nginx` with this to automate SSL and routing.

```yaml
# /home/ubuntu/proxy/docker-compose.yaml
services:
  nginx-proxy:
    image: 'jc21/nginx-proxy-manager:latest'
    ports:
      - '80:80'
      - '443:443'
      - '81:81' # Admin Dashboard
    volumes:
      - ./data:/data
      - ./letsencrypt:/etc/letsencrypt
    networks:
      - bridge-net

networks:
  bridge-net:
    external: true
```

---

## 3. The .NET Backend (Multi-Tenancy Logic)
Instead of 50 APIs, use **Tenant Middleware**.

### A. Tenant Resolution Middleware
Identify the client based on the incoming request URL.

```csharp
// Inside Program.cs or a custom Middleware
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
    {
        // Extract "clientname" from "clientname.jebbs.online"
        var host = context.Request.Host.Host; 
        tenantService.SetTenant(host); 
        
        await _next(context);
    }
}
```

### B. Data Isolation (Entity Framework Core)
Automatically filter data so Client A never sees Client B's data.

```csharp
public class AppDbContext : DbContext
{
    private readonly string _tenantId;

    public AppDbContext(DbContextOptions options, ITenantService ts) : base(options) 
        => _tenantId = ts.GetTenantId();

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Global Query Filter
        modelBuilder.Entity<Product>().HasQueryFilter(p => p.TenantId == _tenantId);
    }
}
```

---

## 4. The Nuxt Frontend (Resource Optimization)
To host 50 sites, **do not run `npm run dev` or `node .output/server`**.

1.  **Build Command:** `npx nuxt generate` (Creates a `/dist` folder).
2.  **Deployment:** Use a simple Nginx container to serve the static files. This uses **~5MB RAM** instead of **150MB**.

```dockerfile
# /home/ubuntu/clients/client-a/Dockerfile
FROM nginx:alpine
COPY ./dist /usr/share/nginx/html
# No Node.js runtime needed on server!
```

---

## 5. Deployment Checklist for New Clients
1.  **Clone Template:** `cp -r ./templates/standard ./clients/new-client`
2.  **Update Content:** Edit the JSON/Markdown files for the new client.
3.  **Build:** `npm run generate`
4.  **Docker Up:** `docker compose up -d`
5.  **Proxy:** Add `new-client.com` in Nginx Proxy Manager GUI pointing to the new container.

---

## 6. Financial & Tax Summary (UK 2026)
* **Target Revenue:** £1,000/mo (50 clients @ £20).
* **Tax Bracket:** 40% (Higher Rate).
* **Strategy:** Keep expenses inside a **Limited Company** to pay 19-25% Corporation Tax instead of 40% Personal Income Tax.
* **Maintenance:** Aim for <10 mins/client/month through automation.

---

### Next Steps for the IDE:
* [ ] Set up **Nginx Proxy Manager**.
* [ ] Refactor .NET API to use **TenantId** in the database.
* [ ] Convert Nuxt templates to **Output: 'static'**.

Would you like me to provide the **GitHub Action** script to automate the deployment of these static sites to your Lightsail instance?