namespace NovaCore.Storage.Domain.Library.ValueObjects;

/// <summary>
/// Generic organizational label, unique per tenant and app
/// </summary>
public sealed class TagName : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 50;

    private TagName(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static TagName Create(string value)
    {
        Guard.NotEmpty(value, "Tag name");

        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length > MaxLength)
            throw ExceptionFactory.ValueTooLarge($"Tag name cannot exceed {MaxLength} characters.");


        return new TagName(normalized);
    }
}
