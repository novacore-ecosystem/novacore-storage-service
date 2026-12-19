using NovaCore.Storage.Application.Abstractions.Storage;

namespace NovaCore.Storage.Application.Features.Resources.Common;

/// <summary>
/// Chooses which image renditions a resource gets
/// </summary>
public static class ImageVariantPlan
{
    private static readonly ImageVariantSpec[] _avatar =
    [
        new("small", 64, 64),
        new("medium", 128, 128),
        new("large", 256, 256),
    ];

    private static readonly ImageVariantSpec[] _default =
    [
        new("thumbnail", 160, 160),
        new("medium", 640, 640),
    ];

    /// <summary>
    /// Gets the renditions for a resource
    /// </summary>
    /// <param name="category">Resource category</param>
    /// <returns>The wanted renditions</returns>
    public static IReadOnlyList<ImageVariantSpec> For(ResourceCategory category) =>
        category.Value == "avatars" ? _avatar : _default;
}
