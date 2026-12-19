namespace NovaCore.Storage.Domain.Resources.ValueObjects;

/// <summary>
/// Original name of an uploaded file, kept as metadata only
/// </summary>
public sealed class FileName : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 255;

    private FileName(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static FileName Create(string value)
    {
        Guard.NotEmpty(value, "File name");

        var normalized = value.Trim();
        if (normalized.Length > MaxLength)
            throw ExceptionFactory.ValueTooLarge($"File name cannot exceed {MaxLength} characters.");

        var hasInvalidChars = normalized.IndexOfAny(['/', '\\', '\0']) >= 0;
        if (hasInvalidChars || normalized is "." or "..")
            throw ExceptionFactory.InvalidFormat("File name cannot contain path separators or control characters.");

        return new FileName(normalized);
    }
}
