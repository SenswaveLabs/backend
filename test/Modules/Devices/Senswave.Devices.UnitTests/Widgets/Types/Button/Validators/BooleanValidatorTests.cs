using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Button;

namespace Senswave.Devices.UnitTests.Widgets.Types.Button.Validators;

[Trait("Collection", "UnitTests")]
public class BooleanValidatorTests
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

        var validator = new ButtonValidator(OperationType.BooleanValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void EmptyPayloadIsNotValid()
    {
        // Arrange
        var widget = new ButtonWidget();
        var validator = new ButtonValidator(OperationType.BooleanValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void RandomPayloadIsNotValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = new string('a', 123)
        };
        var validator = new ButtonValidator(OperationType.BooleanValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void TruePayloadIsValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = "true"
        };
        var validator = new ButtonValidator(OperationType.BooleanValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void FalsePayloadIsValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = "false"
        };
        var validator = new ButtonValidator(OperationType.BooleanValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }
}
