namespace NovaCore.Storage.UnitTests.Domain;

public class ValueObjectTests
{
    [Theory]
    [InlineData("a/b.pdf")]
    [InlineData("a\\b.pdf")]
    [InlineData("..")]
    [InlineData("  ")]
    public void FileName_RejectsPathsAndBlank(string value)
    {
        Should.Throw<Exception>(() => FileName.Create(value));
    }

    [Fact]
    public void FileName_TrimsValue()
    {
        FileName.Create("  a.pdf ").Value.ShouldBe("a.pdf");
    }

    [Theory]
    [InlineData("Invoices", "invoices")]
    [InlineData(" product-images ", "product-images")]
    public void ResourceCategory_NormalizesKebabCase(
        string value,
        string expected)
    {
        ResourceCategory.Create(value).Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData("has space")]
    [InlineData("snake_case")]
    [InlineData("-lead")]
    public void ResourceCategory_RejectsOtherShapes(string value)
    {
        Should.Throw<Exception>(() => ResourceCategory.Create(value));
    }

    [Theory]
    [InlineData("image/webp")]
    [InlineData("Application/PDF")]
    public void MimeType_AcceptsTypeSlashSubtype(string value)
    {
        MimeType.Create(value).Value.ShouldBe(value.ToLowerInvariant());
    }

    [Theory]
    [InlineData("pdf")]
    [InlineData("image/")]
    public void MimeType_RejectsMalformed(string value)
    {
        Should.Throw<Exception>(() => MimeType.Create(value));
    }

    [Fact]
    public void TagName_IsLowercasedAndLimited()
    {
        TagName.Create(" Urgent ").Value.ShouldBe("urgent");
        Should.Throw<Exception>(() => TagName.Create(new string('a', 51)));
    }
}
