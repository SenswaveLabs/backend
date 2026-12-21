namespace Senswave.Presentation.Api.EndTests.Unit;

[Trait("Collection", "UnitTests")]
public class ConfirmationLinkTests
{
    [Fact]
    public void Find_ReturnsUserIdAndCodeFromAnHtmlBody()
    {
        // Arrange
        var html = "<p>Hello</p><a href=\"https://landing.example/confirmEmail?userId=3f2a&amp;code=Q2ZESjhO\">Confirm</a>";

        // Act
        var found = ConfirmationLink.Find(html);

        // Assert
        Assert.Equal(("3f2a", "Q2ZESjhO"), found);
    }

    [Fact]
    public void Find_ReturnsNull_WhenTheBodyHasNoConfirmationLink()
    {
        // Act
        var found = ConfirmationLink.Find("<a href=\"https://landing.example/other\">x</a>");

        // Assert
        Assert.Null(found);
    }
}
