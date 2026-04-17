using Microsoft.EntityFrameworkCore;
using SharedBackend.Data;
using SharedBackend.Middleware;
using SharedBackend.Services;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SharedBackend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

// Load .env variables
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI for Multi-Tenancy & Security
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// DI for Storage (R2 when configured, local dev fallback otherwise)
var r2AccountId  = Env.GetString("R2_ACCOUNT_ID");
var r2AccessKey  = Env.GetString("R2_ACCESS_KEY_ID");
var r2SecretKey  = Env.GetString("R2_SECRET_ACCESS_KEY");
var r2Bucket     = Env.GetString("R2_BUCKET_NAME") is { Length: > 0 } b ? b : "website-media";
var r2PublicUrl  = Env.GetString("R2_PUBLIC_URL");

if (!string.IsNullOrWhiteSpace(r2AccountId) && !string.IsNullOrWhiteSpace(r2AccessKey))
{
    builder.Services.AddSingleton<IStorageService>(
        new R2StorageService(r2AccountId, r2AccessKey, r2SecretKey, r2Bucket, r2PublicUrl));
}
else
{
    // Fall back to local disk — useful during development
    builder.Services.AddSingleton<IStorageService>(sp =>
        new LocalStorageService(
            sp.GetRequiredService<IWebHostEnvironment>(),
            "http://localhost:5023"));
}

// Image processing (resize + WebP conversion)
builder.Services.AddSingleton<IImageProcessor, ImageProcessor>();

// Configure CORS for Nuxt Frontends
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure Database
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(Env.GetString("DB_CONNECTION_STRING"));
});

// Configure JWT Authentication
var jwtSecret = Env.GetString("JWT_SECRET");
var key = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "SharedBackend",
        ValidAudience = "SharedBackendClients",
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("SuperAdminOnly", policy => policy.RequireRole(UserRole.SuperAdmin.ToString()));
    options.AddPolicy("AdminAccess", policy => policy.RequireRole(
        UserRole.SuperAdmin.ToString(),
        UserRole.TenantAdmin.ToString()
    ));
});

var app = builder.Build();

// Run Database Seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    var env = services.GetRequiredService<IWebHostEnvironment>();
    DbSeeder.SeedSuperAdmin(context);
    DbSeeder.SeedSiteConfigs(context, env);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TenantMiddleware>();
app.UseStaticFiles(); // serve local dev uploads from wwwroot/

// ─── Auth ──────────────────────────────────────────────────────────
app.MapPost("/api/login", async (AppDbContext db, IAuthService authService, [FromBody] LoginRequest loginRequest) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == loginRequest.Email);
    if (user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash))
        return Results.Unauthorized();

    if (user.TenantId != null)
    {
        var siteConfig = await db.SiteConfigs.FirstOrDefaultAsync(s => s.TenantId == user.TenantId);
        if (siteConfig != null && !siteConfig.IsActive)
            return Results.Unauthorized(); // Inactive tenant, block login
    }

    var token = authService.GenerateJwtToken(user);
    return Results.Ok(new { Token = token, Role = user.Role.ToString(), TenantId = user.TenantId });
})
.WithName("Login")
.WithOpenApi();

// ─── Site Config (Public) ──────────────────────────────────────────
// GET /api/site-config — resolves tenant from X-Tenant-Id header, returns config JSON
app.MapGet("/api/site-config", async (AppDbContext db, HttpContext ctx) =>
{
    var tenantId = ctx.Request.Headers["X-Tenant-Id"].FirstOrDefault()
                   ?? ctx.Request.Host.Host;

    if (tenantId.StartsWith("www.")) tenantId = tenantId[4..];

    var siteConfig = await db.SiteConfigs.FirstOrDefaultAsync(s => s.TenantId == tenantId);
    if (siteConfig == null || !siteConfig.IsActive)
        return Results.NotFound(new { error = $"No active config found for tenant: {tenantId}" });

    // Return raw JSON as object so it deserialises cleanly on the frontend
    using var doc = JsonDocument.Parse(siteConfig.ConfigJson);
    return Results.Ok(doc.RootElement.Clone());
})
.WithName("GetSiteConfig")
.WithOpenApi();

// ─── Site Config (Admin — requires JWT) ───────────────────────────
// GET /api/admin/site-config — returns full config for requesting tenant
app.MapGet("/api/admin/site-config", async (AppDbContext db, HttpContext ctx) =>
{
    var tenantId = GetTenantIdForAdmin(ctx);
    if (tenantId == null) return Results.Unauthorized();

    var siteConfig = await db.SiteConfigs.FirstOrDefaultAsync(s => s.TenantId == tenantId);
    if (siteConfig == null) return Results.NotFound();

    using var doc = JsonDocument.Parse(siteConfig.ConfigJson);
    return Results.Ok(doc.RootElement.Clone());
})
.RequireAuthorization("AdminAccess")
.WithName("AdminGetSiteConfig")
.WithOpenApi();

// PUT /api/admin/site-config — saves updated config JSON
app.MapPut("/api/admin/site-config", async (AppDbContext db, HttpContext ctx, [FromBody] JsonElement body) =>
{
    var tenantId = GetTenantIdForAdmin(ctx);
    if (tenantId == null) return Results.Unauthorized();

    var siteConfig = await db.SiteConfigs.FirstOrDefaultAsync(s => s.TenantId == tenantId);
    if (siteConfig == null)
    {
        siteConfig = new SiteConfig { TenantId = tenantId };
        db.SiteConfigs.Add(siteConfig);
    }

    siteConfig.ConfigJson = body.GetRawText();
    siteConfig.UpdatedAt = DateTime.UtcNow;
    await db.SaveChangesAsync();

    return Results.Ok(new { message = "Config saved successfully.", updatedAt = siteConfig.UpdatedAt });
})
.RequireAuthorization("AdminAccess")
.WithName("AdminPutSiteConfig")
.WithOpenApi();

// ─── Media Library ─────────────────────────────────────────────────

// GET /api/admin/media — list all media for the requesting tenant
app.MapGet("/api/admin/media", async (AppDbContext db, HttpContext ctx) =>
{
    var tenantId = GetTenantIdForAdmin(ctx);
    if (tenantId == null) return Results.Unauthorized();

    var items = await db.MediaItems
        .OrderByDescending(m => m.UploadedAt)
        .Select(m => new { m.Id, m.Url, m.AltText, m.FileName, m.ContentType, m.FileSize, m.UploadedAt })
        .ToListAsync();

    return Results.Ok(items);
})
.RequireAuthorization("AdminAccess")
.WithName("AdminGetMedia")
.WithOpenApi();

// POST /api/admin/media — upload + resize + convert to WebP, then persist metadata
app.MapPost("/api/admin/media", async (
    HttpContext ctx,
    AppDbContext db,
    IStorageService storage,
    IImageProcessor imageProcessor,
    IFormFile file,
    [FromForm] string? altText,
    [FromForm] int? maxWidth) =>
{
    var tenantId = GetTenantIdForAdmin(ctx);
    if (tenantId == null) return Results.Unauthorized();

    // SVG bypasses ImageSharp (vector format — not raster)
    var rasterTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/webp", "image/gif" };
    var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/webp", "image/gif", "image/svg+xml" };

    if (!allowedTypes.Contains(file.ContentType.ToLower()))
        return Results.BadRequest(new { error = "Only image files are allowed (jpeg, png, webp, gif, svg)." });

    const long maxBytes = 30 * 1024 * 1024; // raised to 30 MB for large originals
    if (file.Length > maxBytes)
        return Results.BadRequest(new { error = "File exceeds the 30 MB limit." });

    string uploadUrl;
    string storedFileName;
    string storedContentType;
    long storedSize;

    if (rasterTypes.Contains(file.ContentType.ToLower()))
    {
        // Process: resize + convert to WebP
        var width = maxWidth is > 0 and <= 8000 ? maxWidth.Value : 1920;
        await using var inputStream = file.OpenReadStream();
        var (processed, newFileName, newContentType) = await imageProcessor.ProcessAsync(
            inputStream, file.FileName, width);

        await using (processed)
        {
            storedSize = processed.Length > 0 ? processed.Length : file.Length;
            uploadUrl = await storage.UploadAsync(processed, newFileName, newContentType, tenantId);
        }

        storedFileName    = newFileName;
        storedContentType = newContentType;
    }
    else
    {
        // SVG — upload as-is
        await using var inputStream = file.OpenReadStream();
        uploadUrl         = await storage.UploadAsync(inputStream, file.FileName, file.ContentType, tenantId);
        storedFileName    = file.FileName;
        storedContentType = file.ContentType;
        storedSize        = file.Length;
    }

    var item = new MediaItem
    {
        TenantId    = tenantId,
        Url         = uploadUrl,
        AltText     = altText ?? string.Empty,
        FileName    = storedFileName,
        ContentType = storedContentType,
        FileSize    = storedSize,
        UploadedAt  = DateTime.UtcNow
    };

    db.MediaItems.Add(item);
    await db.SaveChangesAsync();

    return Results.Created($"/api/admin/media/{item.Id}", new
    {
        item.Id, item.Url, item.AltText, item.FileName,
        item.ContentType, item.FileSize, item.UploadedAt
    });
})
.RequireAuthorization("AdminAccess")
.DisableAntiforgery()
.WithName("AdminUploadMedia")
.WithOpenApi();

// PATCH /api/admin/media/{id} — update alt text only
app.MapPatch("/api/admin/media/{id:int}", async (
    int id, AppDbContext db, HttpContext ctx,
    [FromBody] UpdateAltTextRequest req) =>
{
    var tenantId = GetTenantIdForAdmin(ctx);
    if (tenantId == null) return Results.Unauthorized();

    var item = await db.MediaItems.FirstOrDefaultAsync(m => m.Id == id);
    if (item == null) return Results.NotFound();

    item.AltText = req.AltText ?? string.Empty;
    await db.SaveChangesAsync();
    return Results.Ok(new { item.Id, item.AltText });
})
.RequireAuthorization("AdminAccess")
.WithName("AdminUpdateMediaAltText")
.WithOpenApi();

// DELETE /api/admin/media/{id} — remove from DB (R2 deletion optional for now)
app.MapDelete("/api/admin/media/{id:int}", async (
    int id, AppDbContext db, HttpContext ctx) =>
{
    var tenantId = GetTenantIdForAdmin(ctx);
    if (tenantId == null) return Results.Unauthorized();

    var item = await db.MediaItems.FirstOrDefaultAsync(m => m.Id == id);
    if (item == null) return Results.NotFound();

    db.MediaItems.Remove(item);
    await db.SaveChangesAsync();
    return Results.NoContent();
})
.RequireAuthorization("AdminAccess")
.WithName("AdminDeleteMedia")
.WithOpenApi();

// GET /api/admin/tenants — SuperAdmin only: list all tenants
app.MapGet("/api/admin/tenants", async (AppDbContext db) =>
{
    var tenants = await db.SiteConfigs
        .Select(s => new { s.TenantId, s.UpdatedAt, s.IsActive })
        .ToListAsync();

    // Include the primary admin email for each tenant
    var tenantIds = tenants.Select(t => t.TenantId).ToList();
    var admins = await db.Users
        .Where(u => u.Role == UserRole.TenantAdmin && tenantIds.Contains(u.TenantId!))
        .ToListAsync();

    var result = tenants.Select(t => new {
        t.TenantId,
        t.UpdatedAt,
        t.IsActive,
        AdminEmail = admins.FirstOrDefault(a => a.TenantId == t.TenantId)?.Email
    });

    return Results.Ok(result);
})
.RequireAuthorization("SuperAdminOnly")
.WithName("GetAllTenants")
.WithOpenApi();

// POST /api/admin/tenants — SuperAdmin only: Create new tenant
app.MapPost("/api/admin/tenants", async (AppDbContext db, [FromBody] CreateTenantRequest req) =>
{
    var existingConfig = await db.SiteConfigs.FirstOrDefaultAsync(s => s.TenantId == req.TenantId);
    if (existingConfig != null)
        return Results.BadRequest(new { error = "Tenant already exists" });

    var existingUser = await db.Users.FirstOrDefaultAsync(u => u.Email == req.AdminEmail);
    if (existingUser != null)
        return Results.BadRequest(new { error = "User with this email already exists" });

    var defaultConfig = new {
        tenantId = req.TenantId,
        siteName = req.SiteName,
        theme = new {
            primaryColor = "#0f172a",
            secondaryColor = "#f8fafc",
            navbarType = "Standard",
            footerDescription = $"Welcome to {req.SiteName}. This site is currently under construction."
        },
        navigation = new object[] {
            new { label = "HOME", path = "/" }
        },
        pages = new {
            index = new {
                seo = new {
                    title = "Home",
                    description = $"Welcome to {req.SiteName}"
                },
                sections = new object[] {
                    new {
                        type = "HeroText",
                        badge = "NEW LAUNCH",
                        title = req.SiteName.ToUpper(),
                        subtitle = "This site has just been created and is awaiting content.",
                        image = "https://images.unsplash.com/photo-1486406146926-c627a92ad1ab?q=80&w=2070",
                        primaryCta = "OUR WORK",
                        primaryCtaLink = "/",
                        secondaryCta = "CONTACT",
                        secondaryCtaLink = "/"
                    }
                }
            }
        }
    };

    var siteConfig = new SiteConfig
    {
        TenantId = req.TenantId,
        ConfigJson = JsonSerializer.Serialize(defaultConfig, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }),
        IsActive = true,
        UpdatedAt = DateTime.UtcNow
    };
    db.SiteConfigs.Add(siteConfig);

    var appUser = new AppUser
    {
        Email = req.AdminEmail,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.AdminPassword),
        Role = UserRole.TenantAdmin,
        TenantId = req.TenantId
    };
    db.Users.Add(appUser);

    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Tenant created successfully" });
})
.RequireAuthorization("SuperAdminOnly")
.WithName("CreateTenant")
.WithOpenApi();

// PATCH /api/admin/tenants/{tenantId}/status — SuperAdmin only: Toggle active status
app.MapPatch("/api/admin/tenants/{tenantId}/status", async (string tenantId, AppDbContext db, [FromBody] UpdateTenantStatusRequest req) =>
{
    var siteConfig = await db.SiteConfigs.FirstOrDefaultAsync(s => s.TenantId == tenantId);
    if (siteConfig == null)
        return Results.NotFound(new { error = "Tenant not found" });

    siteConfig.IsActive = req.IsActive;
    await db.SaveChangesAsync();

    return Results.Ok(new { message = "Tenant status updated successfully" });
})
.RequireAuthorization("SuperAdminOnly")
.WithName("UpdateTenantStatus")
.WithOpenApi();

// ─── Legacy product endpoints ──────────────────────────────────────
app.MapGet("/api/products", async (AppDbContext dbContext) =>
    await dbContext.Products.ToListAsync())
.WithName("GetProducts")
.WithOpenApi();

app.MapPost("/api/products", async (AppDbContext dbContext, [FromBody] Product product) =>
{
    dbContext.Products.Add(product);
    await dbContext.SaveChangesAsync();
    return Results.Created($"/api/products/{product.Id}", product);
})
.WithName("CreateProduct")
.WithOpenApi();

app.Run();

// ─── Helpers ──────────────────────────────────────────────────────
static string? GetTenantIdForAdmin(HttpContext ctx)
{
    var role = ctx.User.FindFirstValue(ClaimTypes.Role);
    // SuperAdmin can pass any X-Tenant-Id header; TenantAdmin is locked to their own
    if (role == UserRole.SuperAdmin.ToString())
    {
        return ctx.Request.Headers["X-Tenant-Id"].FirstOrDefault()
               ?? ctx.Request.Host.Host;
    }
    // TenantAdmin: read their tenantId from JWT claim
    return ctx.User.FindFirstValue("TenantId");
}

public record LoginRequest(string Email, string Password);
public record UpdateAltTextRequest(string? AltText);
public record CreateTenantRequest(string TenantId, string SiteName, string AdminEmail, string AdminPassword);
public record UpdateTenantStatusRequest(bool IsActive);
