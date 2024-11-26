using Senswave.Devices.Application.Widgets.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.Widgets.Types.Switch;

namespace Senswave.Devices.UnitTests.Widgets.Types.Switch;

[Trait("Collection", "UnitTests")]
public class SwitchWidgetInterpreterTests
{
    private readonly Mock<ILogger<WidgetInterpreter>> _logger = new();
    private readonly Mock<IWidgetQueryRepository> _repository = new();

#pragma warning disable CA1859 // Używaj konkretnych typów, aby zwiększyć wydajność – gdy jest to możliwe
    private readonly IWidgetInterpreter _widgetInterpreter;
#pragma warning restore CA1859 // Używaj konkretnych typów, aby zwiększyć wydajność – gdy jest to możliwe

    public SwitchWidgetInterpreterTests()
    {
        _widgetInterpreter = new WidgetInterpreter(_repository.Object, _logger.Object);
    }

    [Fact]
    public async Task SwitchInterpreted()
    {
        // Arrange
        var widget = GetSwitch();

        // Act
        var result = await _widgetInterpreter.Interpret(widget);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task CorrectCurrentValue()
    {
        // Arrange
        var widget = GetSwitch();

        // Act
        var result = await _widgetInterpreter.Interpret(widget);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("true", result.Data.Display["current"]!.ToString());
    }

    private static Widget GetSwitch()
    {
        var configuration = new SwitchWidget
        {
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
                        Value = "true",
                        ProcessedAtUtc = DateTime.UtcNow
                    },
                    new OperationValue
                    {
                        Value = "false",
                        ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-1)
                    }
                ]
            },
            Type = WidgetType.Switch,
        };
    }
}
