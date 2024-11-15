using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Button;

namespace Senswave.Devices.UnitTests.Widgets.Types.Button.Validators;

[Trait("Collection", "UnitTests")]
public class NumberValidatorTests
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

        var validator = new ButtonValidator(OperationType.NumberValue);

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

        var validator = new ButtonValidator(OperationType.NumberValue);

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

        var validator = new ButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DotDelimeterPayloadIsValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = "123.12321"
        };

        var validator = new ButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CommaDelimeterPayloadIsValid()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = "123,12321"
        };

        var validator = new ButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CommaIsChangedToDot()
    {
        // Arrange
        var widget = new ButtonWidget
        {
            Value = "123,12321"
        };

        var validator = new ButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal("123.12321", widget.Value);
    }
}
