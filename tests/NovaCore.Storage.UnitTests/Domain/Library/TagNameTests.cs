namespace NovaCore.Storage.UnitTests.Domain.Library;

public class TagNameTests
{
    [Fact]
    public void TagName_IsLowercasedAndLimited()
    {
        TagName.Create(" Urgent ").Value.ShouldBe("urgent");
        Should.Throw<Exception>(() => TagName.Create(new string('a', 51)));
    }
}

