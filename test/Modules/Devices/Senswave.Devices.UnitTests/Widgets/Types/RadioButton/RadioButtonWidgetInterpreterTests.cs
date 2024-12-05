using Senswave.Devices.Application.Widgets.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;

namespace Senswave.Devices.UnitTests.Widgets.Types.RadioButton;

[Trait("Collection", "UnitTests")]
public class RadioButtonWidgetInterpreterTests
{
    private readonly Mock<ILogger<WidgetInterpreter>> _logger = new();
    private readonly Mock<IWidgetQueryRepository> _repository = new();

#pragma warning disable CA1859 // Używaj konkretnych typów, aby zwiększyć wydajność – gdy jest to możliwe
    private readonly IWidgetInterpreter _widgetInterpreter;
#pragma warning restore CA1859 // Używaj konkretnych typów, aby zwiększyć wydajność – gdy jest to możliwe

    public RadioButtonWidgetInterpreterTests()
    {
        _widgetInterpreter = new WidgetInterpreter(_repository.Object, _logger.Object);
    }

    [Fact]
    public async Task WidgetInterprededWithoutCurrentValuie()
    {
        // Arrange
        var widget = GetTextRadioButton();
        widget.Operation.OperationValues = [];

        // Act
        var result = await _widgetInterpreter.Interpret(widget);

        // Assert
        Assert.Null(result.Display["current"]);
    }

    [Fact]
    public async Task WidgetInterprededWithCurrentValuie()
    {
        // Arrange
        var widget = GetTextRadioButton();

        // Act
        var result = await _widgetInterpreter.Interpret(widget);

        // Assert
        Assert.Equal(WidgetType.RadioButton, result.Type);
        Assert.NotNull(result.Display["current"]);
    }

    [Fact]
    public async Task CorrectCurrentByOperationValueForTextOperation()
    {
        // Arrange
        var widget = GetTextRadioButton();

        // Act
        var result = await _widgetInterpreter.Interpret(widget);

        // Assert
        Assert.Equal("label1", result.Display["current"]!["name"]!.ToString());
    }

    [Fact]
    public async Task CorrectCurrentByOperationValueForNumericOperation()
    {
        // Arrange
        var widget = GetNumericRadioButton();

        // Act
        var result = await _widgetInterpreter.Interpret(widget);

        // Assert
        Assert.Equal("label1", result.Display["current"]!["name"]!.ToString());
    }

    private static Widget GetTextRadioButton()
    {
        var configuration = new RadioButtonWidget
        {
            Options = [
                new() {
                    Value = "value1",
                    Name = "label1",
                    Icon = "icon1",
                    Order = 1
                },
                new() {
                    Value = "value2",
                    Name = "label1",
                    Icon = "icon1",
                    Order = 2
                }
                ]
        };

        return new()
        {
            Layout = new()
            {
                Name = "name",
                Icon = "icon",
            },
            Position = new()
            {
                X = 0,
                Y = 0,
                Width = 5,
                Height = 1
            },
            WidgetConfiguration = JsonSerializer.Serialize(configuration),
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            WidgetEnabled = true,
            Operation = new Operation
            {
                OperationType = OperationType.TextValue,
                OperationConfiguration = "{}",
                OperationValues = [
                    new OperationValue
                    {
                        Value = "value1",
                        ProcessedAtUtc = DateTime.UtcNow
                    },
                    new OperationValue
                    {
                        Value = "value1",
                        ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1)
                    }
                ]
            },
            Type = WidgetType.RadioButton,
        };
    }

    private static Widget GetNumericRadioButton()
    {
        var configuration = new RadioButtonWidget
        {
            Options = [
                new() {
                    Value = "3.123",
                    Name = "label1",
                    Icon = "icon1",
                    Order = 1
                },
                new() {
                    Value = "2.123",
                    Name = "label1",
                    Icon = "icon1",
                    Order = 2
                }
            ]
        };

        return new()
        {
            Layout = new()
            {
                Name = "name",
                Icon = "icon",
            },
            Position = new()
            {
                X = 0,
                Y = 0,
                Width = 5,
                Height = 1
            },
            WidgetConfiguration = JsonSerializer.Serialize(configuration),
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            WidgetEnabled = true,
            Operation = new Operation
            {
                OperationType = OperationType.TextValue,
                OperationConfiguration = "{}",
                OperationValues = [
                    new OperationValue
                    {
                        Value = "3.123",
                        ProcessedAtUtc = DateTime.UtcNow
                    },
                    new OperationValue
                    {
                        Value = "2.123",
                        ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1)
                    }
                ]
            },
            Type = WidgetType.RadioButton,
        };
    }
}
