using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using Senswave.Devices.UnitTests.Widgets.Types.RadioButton;

namespace Senswave.Devices.UnitTests.Widgets.Types.RadioButton.Operations;

[Trait("Collection", "UnitTests")]
public class TextOperationValidatorTests
{
    [Fact]
    public void RandomPayloadIsValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options = [
                new RadioButtonOption { Name = "asd", Order = 1, Icon = "asd", Value = "dfgh" },
                RadioButtonValidatorTests.ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void EmptyValueIsAllowed()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "asd", Order = 1, Icon = "asd", Value = "" },
                RadioButtonValidatorTests.ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void TooLongValue()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "asd", Order = 1, Icon = new string('a', 27), Value = new string('a', 267) },
                RadioButtonValidatorTests.ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }
}
