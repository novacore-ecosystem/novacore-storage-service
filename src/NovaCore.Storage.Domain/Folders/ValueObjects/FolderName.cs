namespace NovaCore.Storage.Domain.Folders.ValueObjects;

/// <summary>
/// Display name of a virtual folder
/// </summary>
public sealed class FolderName : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 255;

    private FolderName(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static FolderName Create(string value)
    {
        Guard.NotEmpty(value, "Folder name");

        var normalized = value.Trim();
        if (normalized.Length > MaxLength)
            throw ExceptionFactory.ValueTooLarge($"Folder name cannot exceed {MaxLength} characters.");

        var hasInvalidChars = normalized.IndexOfAny(['/', '\\', '\0']) >= 0;
        if (hasInvalidChars || normalized is "." or "..")
            throw ExceptionFactory.InvalidFormat("Folder name cannot contain path separators or control characters.");

        return new FolderName(normalized);
    }
}
