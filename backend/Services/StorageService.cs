using Amazon;
using Amazon.S3;
using Amazon.S3.Model;

namespace SharedBackend.Services;

// ─── Interface ────────────────────────────────────────────────────────────────
public interface IStorageService
{
    /// <summary>Uploads a file and returns its public URL.</summary>
    Task<string> UploadAsync(Stream stream, string fileName, string contentType, string tenantId);

    /// <summary>True when the backing store is properly configured.</summary>
    bool IsConfigured { get; }
}

// ─── Cloudflare R2 Implementation ─────────────────────────────────────────────
public class R2StorageService : IStorageService
{
    private readonly IAmazonS3 _s3;
    private readonly string _bucket;
    private readonly string _publicUrl;

    public bool IsConfigured => true;

    public R2StorageService(string accountId, string accessKey, string secretKey, string bucket, string publicUrl)
    {
        _bucket = bucket;
        _publicUrl = publicUrl.TrimEnd('/');

        // R2 uses an account-specific endpoint; the region is "auto"
        var config = new AmazonS3Config
        {
            ServiceURL = $"https://{accountId}.r2.cloudflarestorage.com",
            ForcePathStyle = true,   // R2 requires path-style URLs
        };

        _s3 = new AmazonS3Client(accessKey, secretKey, config);
    }

    public async Task<string> UploadAsync(Stream stream, string fileName, string contentType, string tenantId)
    {
        var extension = Path.GetExtension(fileName);
        var key = $"{tenantId}/{Guid.NewGuid()}{extension}";

        var request = new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            InputStream = stream,
            ContentType = contentType,
            // Files served publicly — R2 bucket must have public access enabled
        };

        await _s3.PutObjectAsync(request);

        return $"{_publicUrl}/{key}";
    }
}

// ─── Local Dev Fallback ────────────────────────────────────────────────────────
// When R2 env vars are not configured, files are saved to wwwroot/uploads/ and
// served as static files. Good enough for local development.
public class LocalStorageService : IStorageService
{
    private readonly string _webRootPath;
    private readonly string _baseUrl;

    public bool IsConfigured => false;

    public LocalStorageService(IWebHostEnvironment env, string baseUrl)
    {
        _webRootPath = env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        _baseUrl = baseUrl.TrimEnd('/');
    }

    public async Task<string> UploadAsync(Stream stream, string fileName, string contentType, string tenantId)
    {
        var uploadDir = Path.Combine(_webRootPath, "uploads", tenantId);
        Directory.CreateDirectory(uploadDir);

        var extension = Path.GetExtension(fileName);
        var savedName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadDir, savedName);

        await using var fs = File.Create(filePath);
        await stream.CopyToAsync(fs);

        return $"{_baseUrl}/uploads/{tenantId}/{savedName}";
    }
}
