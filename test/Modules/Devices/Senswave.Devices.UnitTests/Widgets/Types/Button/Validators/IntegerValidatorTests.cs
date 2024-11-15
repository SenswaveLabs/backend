using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Button;

namespace Senswave.Devices.UnitTests.Widgets.Types.Button.Validators;

[Trait("Collection", "UnitTests")]
public class IntegerValidatorTests
{
    [Fact]
    public void NullIsNotValid()
    {
        // Arrange
#pragma warning disable CS8625 // Nie można przekonwertować literału o wartości null na nienullowalny typ referencyjny.
        var widget = new ButtonWidget()
        {
            Value = null
        };
#pragma warning restore CS8625 // Nie można przekonwertować literału o wartości null na nienullowalny typ referencyjny.

        var validator = new ButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void EmptyPayloadIsNotValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = ""
        };
        var validator = new ButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void IntegerPayloadIsValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = "123"
        };
        var validator = new ButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void NegativeIntegerPayloadIsValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = "-123"
        };
        var validator = new ButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void TooBigIntegerPayloadIsNotValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = $"{long.MaxValue}1"
        };
        var validator = new ButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void TooLowIntegerPayloadIsNotValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = $"{long.MinValue}1"
        };
        var validator = new ButtonValidator(OperationType.IntegerValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }
}
