using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;

namespace Senswave.Devices.UnitTests.Widgets.Types.RadioButton.Validators;

[Trait("Collection", "UnitTests")]
public class IntegerOperationValidatorTests
{
    [Fact]
    public void EmptyPayloadIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order = 1, Icon = "ASD", Name = "asd", Value = "" }
            ]
        };
        var validator = new RadioButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void RandomValueIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order = 1, Icon = "ASD", Name = "asd", Value = "sdfg123534" }
            ]
        };
        var validator = new RadioButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void IntegerPayloadIsValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order = 1, Icon = "ASD", Name = "asd", Value = "123534" }
            ]
        };
        var validator = new RadioButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void NegativeIntegerPayloadIsValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order = 1, Icon = "ASD", Name = "asd", Value = "-1234" }
            ]
        };
        var validator = new RadioButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void TooBigIntegerPayloadIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order = 1, Icon = "ASD", Name = "asd", Value = $"{long.MaxValue}1" }
            ]
        };
        var validator = new RadioButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void TooLowIntegerPayloadIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order = 1, Icon = "ASD", Name = "asd", Value = $"{long.MinValue}1" }
            ]
        };
        var validator = new RadioButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }
}
