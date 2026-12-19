namespace NovaCore.Storage.Application.Abstractions.Storage;

public interface IImageProcessor
{
    /// <summary>
    /// Whether the media type is an image this processor can read
    /// </summary>
    /// <param name="mimeType">Media type</param>
    /// <returns>True when supported</returns>
    bool CanProcess(string mimeType);

    /// <summary>
    /// Makes renditions of an image
    /// </summary>
    /// <param name="source">Original content</param>
    /// <param name="specs">Wanted renditions</param>
    /// <returns>One variant per spec</returns>
    Task<IReadOnlyList<ImageVariant>> GenerateVariantsAsync(
        Stream source,
        IReadOnlyList<ImageVariantSpec> specs,
        CancellationToken ct = default);
}
