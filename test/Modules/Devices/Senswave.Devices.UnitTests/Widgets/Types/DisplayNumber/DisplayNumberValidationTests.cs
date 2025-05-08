namespace Senswave.Devices.UnitTests.Widgets.Types.DisplayNumber;

[Trait("Collection", "UnitTests")]
public class DisplayNumberValidationTests : BaseDisplayNumberTests
{
    [Fact]
    public async Task ValidWidget()
    {
        // Arrange
        var widget = IntegerRangedWidget;

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData("aA1±+-")]
    [InlineData("°µΩ‰%?℃℉")]
    [InlineData("")]
    public async Task ValidUnits(string unit)
    {
        // Arrange
        var widget = IntegerRangedWidget;
        widget.Configuration["unit"] = unit;

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData("true!/4")]
    [InlineData("abcdersazxa")]
    [InlineData("/\\|\'\"")]
    [InlineData("()[]{}")]
    [InlineData("=;:?")]
    [InlineData(".,@#$^*")]
    public async Task UnitValidationWorks(string unit)
    {
        // Arrange
        var widget = IntegerRangedWidget;
        widget.Configuration["unit"] = unit;

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task TextOperationNotValid()
    {
        // Arrange
        var widget = IntegerRangedWidget;
        widget.Operation = TextOperation;

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task BooleanOperationNotValid()
    {
        // Arrange
        var widget = IntegerRangedWidget;
        widget.Operation = BoleanOperation;

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsFailure);
    }
}
