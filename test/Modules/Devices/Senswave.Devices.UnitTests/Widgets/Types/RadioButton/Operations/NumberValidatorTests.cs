using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using Senswave.Devices.UnitTests.Widgets.Types.RadioButton;

namespace Senswave.Devices.UnitTests.Widgets.Types.RadioButton.Operations;

[Trait("Collection", "UnitTests")]
public class NumberOperationValidatorTests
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
                new RadioButtonOption { Order =1 , Icon = "ASD", Name = "asd", Value = "" }
            ]
        };
        var validator = new RadioButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void RandomPayloadIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order =1 , Icon = "ASD", Name = "asd", Value = "sad2.32" }
            ]
        };

        var validator = new RadioButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DotDelimeterPayloadIsValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order =1 , Icon = "ASD", Name = "asd", Value = "123.12321" }
            ]
        };

        var validator = new RadioButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void DotDelimeterNegativePayloadIsValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order =1 , Icon = "ASD", Name = "asd", Value = "-123.12321" }
            ]
        };

        var validator = new RadioButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CommaDelimeterPayloadIsValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order =1 , Icon = "ASD", Name = "asd", Value = "123,12321" }
            ]
        };

        var validator = new RadioButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CommaDelimeterNegativePayloadIsValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                RadioButtonValidatorTests.ValidOptionForAll,
                new RadioButtonOption { Order =1 , Icon = "ASD", Name = "asd", Value = "-123,12321" }
            ]
        };

        var validator = new RadioButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void CommaIsChangedToDot()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                new RadioButtonOption { Order = 1 , Icon = "ASD", Name = "asd", Value = "123,12321" },
                RadioButtonValidatorTests.ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal("123.12321", widget.Options.First().Value);
    }

    [Fact]
    public void CommaIsChangedToDotWithNegative()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options =
            [
                new RadioButtonOption { Order = 1 , Icon = "ASD", Name = "asd", Value = "-123,12321" },
                RadioButtonValidatorTests.ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.NumberValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.True(result.IsValid);
        Assert.Equal("-123.12321", widget.Options.First().Value);
    }
}
