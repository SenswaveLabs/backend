using Newtonsoft.Json.Linq;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Widgets.Types.Button;

[Trait("Collection", "UnitTests")]
public class ButtonValidationTests : BaseWidgetTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ValidBooleanButton(bool value)
    {
        // Arrange
        var widget = BooleanWidget(value);

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData("true")]
    [InlineData("false")]
    [InlineData(0)]
    [InlineData(123.1)]
    public async Task InvalidBooleanButton(object value)
    {
        // Arrange
        var widget = BooleanWidget(value);

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsFailure);
    }

    [Theory]
    [InlineData(100)]
    [InlineData(-100)]
    public async Task ValidIntegerButton(int value)
    {
        // Arrange
        var widget = IntegerRangedWidget(value);

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(101)]
    [InlineData(-101)]
    [InlineData(true)]
    [InlineData("true")]
    public async Task InvalidIntegerButton(object value)
    {
        // Arrange
        var widget = IntegerRangedWidget(value);

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsFailure);
    }

    [Theory]
    [InlineData(99.9)]
    [InlineData(-99.9)]
    public async Task ValidNumberButton(int value)
    {
        // Arrange
        var widget = NumberRanngedWidget(value);

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData(100.1)]
    [InlineData(-100.1)]
    [InlineData(true)]
    [InlineData("true")]
    public async Task InvalidNumberButton(object value)
    {
        // Arrange
        var widget = NumberRanngedWidget(value);

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task TextOperationNotAllowed()
    {
        // Arrange
        var widget = BooleanWidget(true);
        widget.Operation = new Operation
        {
            Id = widget.OperationId,

            Type = OperationType.TextValue

        };

        // Act
        var result = await BaseValidationTest(widget);

        // Assert
        Assert.True(result.IsFailure);
    }
}
