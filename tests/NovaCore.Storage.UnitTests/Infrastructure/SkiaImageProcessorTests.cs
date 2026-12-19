using NovaCore.Storage.Application.Abstractions.Storage;
using NovaCore.Storage.Infrastructure.ImageProcessing;

using SkiaSharp;

namespace NovaCore.Storage.UnitTests.Infrastructure;

public class SkiaImageProcessorTests
{
    private static MemoryStream Png(
        int width,
        int height)
    {
        using var bitmap = new SKBitmap(width, height);
        bitmap.Erase(SKColors.Red);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        return new MemoryStream(data.ToArray());
    }

    [Fact]
    public async Task GenerateVariants_FitsInsideBoundsKeepingRatioAsWebp()
    {
        var processor = new SkiaImageProcessor();

        var variants = await processor.GenerateVariantsAsync(
            Png(400, 200),
            [new("thumbnail", 100, 100)]);

        var variant = variants.ShouldHaveSingleItem();
        variant.ContentType.ShouldBe("image/webp");
        using var decoded = SKBitmap.Decode(variant.Content);
        decoded.Width.ShouldBe(100);
        decoded.Height.ShouldBe(50);
    }

    [Fact]
    public async Task GenerateVariants_DoesNotUpscale()
    {
        var processor = new SkiaImageProcessor();

        var variants = await processor.GenerateVariantsAsync(
            Png(40, 20),
            [new("large", 256, 256)]);

        using var decoded = SKBitmap.Decode(variants[0].Content);
        decoded.Width.ShouldBe(40);
    }

    [Theory]
    [InlineData("image/png", true)]
    [InlineData("application/pdf", false)]
    public void CanProcess_OnlyRasterImages(
        string mimeType,
        bool expected)
    {
        new SkiaImageProcessor().CanProcess(mimeType).ShouldBe(expected);
    }
}
