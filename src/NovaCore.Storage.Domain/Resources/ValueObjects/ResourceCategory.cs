using System.Text.RegularExpressions;

namespace NovaCore.Storage.Domain.Resources.ValueObjects;

/// <summary>
/// Subtype of a resource inside its type, used for grouping
/// </summary>
public sealed partial class ResourceCategory : StringValueObject
{
    /// <summary>Longest accepted value</summary>
    public const int MaxLength = 64;

    private ResourceCategory(string value) : base(value)
    {
    }

    /// <summary>
    /// Creates a normalized value
    /// </summary>
    /// <param name="value">Raw value</param>
    /// <returns>The value object</returns>
    public static ResourceCategory Create(string value)
    {
        Guard.NotEmpty(value, "Category");

        var normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length > MaxLength)
            throw ExceptionFactory.ValueTooLarge($"Category cannot exceed {MaxLength} characters.");

        if (!Format().IsMatch(normalized))
            throw ExceptionFactory.InvalidFormat("Category must be lowercase kebab-case, e.g. \"invoices\".");

        return new ResourceCategory(normalized);
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex Format();
}
