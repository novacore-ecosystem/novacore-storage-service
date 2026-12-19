using NovaCore.Storage.Application.Abstractions.Storage;

using SkiaSharp;

namespace NovaCore.Storage.Infrastructure.ImageProcessing;

/// <summary>
/// Makes WebP renditions of raster images
/// </summary>
public sealed class SkiaImageProcessor : IImageProcessor
{
    private static readonly HashSet<string> _supported =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif",
        "image/bmp",
    ];

    public bool CanProcess(string mimeType) => _supported.Contains(mimeType);

    public async Task<IReadOnlyList<ImageVariant>> GenerateVariantsAsync(
        Stream source,
        IReadOnlyList<ImageVariantSpec> specs,
        CancellationToken ct = default)
    {
        await using var buffer = new MemoryStream();
        await source.CopyToAsync(buffer, ct);

        using var original = SKBitmap.Decode(buffer.ToArray())
            ?? throw new InvalidOperationException("The image cannot be decoded.");

        var variants = new List<ImageVariant>();
        foreach (var spec in specs)
        {
            variants.Add(Render(original, spec));
        }

        return variants;
    }

    private static ImageVariant Render(
        SKBitmap original,
        ImageVariantSpec spec)
    {
        var scale = Math.Min(
            1d,
            Math.Min(
                (double)spec.MaxWidth / original.Width,
                (double)spec.MaxHeight / original.Height));
        var width = Math.Max(1, (int)Math.Round(original.Width * scale));
        var height = Math.Max(1, (int)Math.Round(original.Height * scale));

        using var resized = original.Resize(
            new SKImageInfo(width, height),
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear))
            ?? throw new InvalidOperationException("The image cannot be resized.");
        using var image = SKImage.FromBitmap(resized);
        using var data = image.Encode(SKEncodedImageFormat.Webp, 80);

        return new ImageVariant(
            spec.Name,
            data.ToArray(),
            "image/webp");
    }
}
