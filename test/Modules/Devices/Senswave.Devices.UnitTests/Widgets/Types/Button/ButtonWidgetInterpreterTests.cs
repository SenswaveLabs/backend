using Senswave.Devices.Application.Widgets.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Types.Button;

namespace Senswave.Devices.UnitTests.Widgets.Types.Button;

[Trait("Collection", "UnitTests")]
public class ButtonWidgetInterpreterTests
{
    private readonly Mock<ILogger<WidgetInterpreter>> _logger = new();
    private readonly Mock<IWidgetQueryRepository> _repository = new();
    private readonly WidgetInterpreter _widgetInterpreter;

    public ButtonWidgetInterpreterTests()
    {
        _widgetInterpreter = new WidgetInterpreter(_repository.Object, _logger.Object);
    }

    [Fact]
    public async Task WidgetInterpreded()
    {
        // Arrange
        var widget = GetNumericButton();

        // Act
        var result = await _widgetInterpreter.Interpret(widget);

        // Assert
        Assert.Equal(WidgetType.Button, result.Type);
    }

    private static Widget GetNumericButton()
    {
        var configuration = new ButtonWidget
        {
            Value = "123.4356"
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
            Type = WidgetType.Button,
        };
    }
}