using System.Text.RegularExpressions;

namespace NovaCore.Storage.Domain.Resources.ValueObjects;

/// <summary>
/// Media type of a resource, e.g. image/webp
/// </summary>
public sealed partial class MimeType : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 127;

    private MimeType(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static MimeType Create(string value)
    {
        Guard.NotEmpty(value, "Mime type");

        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length > MaxLength)
            throw ExceptionFactory.ValueTooLarge($"Mime type cannot exceed {MaxLength} characters.");

        if (!Format().IsMatch(normalized))
            throw ExceptionFactory.InvalidFormat("Mime type must look like \"type/subtype\".");

        return new MimeType(normalized);
    }

    [GeneratedRegex(@"^[a-z0-9][a-z0-9!#$&^_.+-]*/[a-z0-9][a-z0-9!#$&^_.+-]*$")]
    private static partial Regex Format();
}
