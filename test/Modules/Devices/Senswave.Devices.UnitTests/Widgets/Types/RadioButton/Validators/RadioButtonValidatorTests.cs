using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;

namespace Senswave.Devices.UnitTests.Widgets.Types.RadioButton.Validators;

[Trait("Collection", "UnitTests")]
public class RadioButtonValidatorTests
{
#pragma warning disable CA2211 // Pola niebędące stałymi nie powinny być widoczne
    public static RadioButtonOption ValidOptionForAll = new() { Name = "ValidOption", Order = 1000, Icon = "icon", Value = "1000" };
#pragma warning restore CA2211 // Pola niebędące stałymi nie powinny być widoczne

    [Fact]
    public void DuplicateNameIsNotAllowed()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "Option1", Order = 1, Icon = "test.png", Value = "1" },
                new RadioButtonOption { Name = "Option1", Order = 2, Icon = "test.png", Value = "2" }
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DuplicateValueIsNotAllowed()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "Option1", Order = 1, Icon = "test.png", Value = "1" },
                new RadioButtonOption { Name = "Option2", Order = 2, Icon = "test.png", Value = "1" }
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DuplicateOrderIsNotAllowed()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "Option1", Order = 1, Icon = "test.png", Value = "1" },
                new RadioButtonOption { Name = "Option2", Order = 1, Icon = "test.png", Value = "2" }
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void TooShortIcon()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "Option1", Order = 1, Icon = "", Value = "1" },
                ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void TooLongIcon()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "Option1", Order = 1, Icon = new string('a', 267), Value = "1" },
                ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void TooShortName()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "", Order = 1, Icon = "asd", Value = "1" },
                ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void TooLongName()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = new string('a', 267), Order = 1, Icon = new string('a', 27), Value = "1" },
                ValidOptionForAll
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DuplicateOrderIsValid()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "asd", Order = 1, Icon = new string('a', 27), Value = new string('a', 213) },
                new RadioButtonOption { Name = "assdfd", Order = 1, Icon = new string('a', 27), Value = new string('a', 23) },
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void NegativeOrderIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget
        {
            Options =
            [
                new RadioButtonOption { Name = "asd", Order = -1, Icon = new string('a', 27), Value = new string('a', 213) },
                new RadioButtonOption { Name = "assdfd", Order = 1, Icon = new string('a', 27), Value = new string('a', 23) },
            ]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void EmptyListIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options = []
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void EmptyOptionIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options = [new RadioButtonOption { }]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void SingleOptionIsNotValid()
    {
        // Arrange
        var widget = new RadioButtonWidget()
        {
            Options = [ValidOptionForAll]
        };

        var validator = new RadioButtonValidator(OperationType.TextValue);

        // Act
        var result = validator.Validate(widget);

        // Assert
        Assert.False(result.IsValid);
    }
}
