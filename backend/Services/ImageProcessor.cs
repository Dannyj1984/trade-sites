using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace SharedBackend.Services;

public interface IImageProcessor
{
    /// <summary>
    /// Resizes the image so its longest edge does not exceed <paramref name="maxWidth"/>,
    /// then encodes it as WebP. Returns the processed bytes and the new filename.
    /// </summary>
    Task<(Stream Output, string FileName, string ContentType)> ProcessAsync(
        Stream input,
        string originalFileName,
        int maxWidth = 1920,
        int quality = 82);
}

public class ImageProcessor : IImageProcessor
{
    public async Task<(Stream Output, string FileName, string ContentType)> ProcessAsync(
        Stream input,
        string originalFileName,
        int maxWidth = 1920,
        int quality = 82)
    {
        using var image = await Image.LoadAsync(input);

        // Only downscale — never upscale
        if (image.Width > maxWidth)
        {
            image.Mutate(ctx => ctx.Resize(new ResizeOptions
            {
                Size    = new Size(maxWidth, 0),   // height = 0 → keep aspect ratio
                Mode    = ResizeMode.Max,
                Sampler = KnownResamplers.Lanczos3
            }));
        }

        // Swap extension for .webp
        var stem    = Path.GetFileNameWithoutExtension(originalFileName);
        var newName = $"{stem}.webp";

        var encoder = new WebpEncoder { Quality = quality };
        var output  = new MemoryStream();
        await image.SaveAsync(output, encoder);
        output.Position = 0;

        return (output, newName, "image/webp");
    }
}
