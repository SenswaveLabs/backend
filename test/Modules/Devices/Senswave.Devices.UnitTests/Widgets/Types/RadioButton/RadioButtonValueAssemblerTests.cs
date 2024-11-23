using Senswave.Devices.Application.Widgets.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using System.Text.Json;

namespace Senswave.Devices.UnitTests.Widgets.Types.RadioButton;

[Trait("Collection", "UnitTests")]
public class RadioButtonValueAssemblerTests
{
    private readonly Mock<IWidgetQueryRepository> _mockRepository;
    private readonly Mock<ILogger<WidgetValueAssembler>> _mockLogger;
    private readonly WidgetValueAssembler _assembler;

    public RadioButtonValueAssemblerTests()
    {
        _mockRepository = new Mock<IWidgetQueryRepository>();
        _mockLogger = new Mock<ILogger<WidgetValueAssembler>>();
        _assembler = new WidgetValueAssembler(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task RadioButtonWidgetReturnsSuccess()
    {
        // Arrange
        var widgetId = Guid.NewGuid();
        var items = new List<RadioButtonOption>
        {
            new() { Icon = "a", Name="a", Order=1, Value="a"},
            new() { Icon = "a", Name="b", Order=2, Value="b"},
            new() { Icon = "a", Name="c", Order=3, Value="c"},
        };
        var widgetConfig = JsonSerializer.Serialize(new RadioButtonWidget { Options = items});

        var widget = new Widget
        {
            Id = widgetId,
            Type = WidgetType.RadioButton,
            WidgetConfiguration = widgetConfig,
            Operation = new Operation
            {
                OperationValues = new List<OperationValue>
                {
                    new OperationValue { Value = "a", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-10) }
                }
            }
        };

        _mockRepository.Setup(r => r.GetWidget(widgetId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(widget);

        // Act
        var result = await _assembler.AssembleValue(widgetId, "a", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("a", result.Data);
    }

    [Fact]
    public async Task RadioButtonWidgetReturnsFailuerIfOptionDoesNotExist()
    {
        // Arrange
        var widgetId = Guid.NewGuid();
        var items = new List<RadioButtonOption>
        {
            new() { Icon = "a", Name="a", Order=1, Value="a"},
            new() { Icon = "a", Name="b", Order=2, Value="b"},
            new() { Icon = "a", Name="c", Order=3, Value="c"},
        };
        var widgetConfig = JsonSerializer.Serialize(new RadioButtonWidget { Options = items });

        var widget = new Widget
        {
            Id = widgetId,
            Type = WidgetType.RadioButton,
            WidgetConfiguration = widgetConfig,
            Operation = new Operation
            {
                OperationValues = new List<OperationValue>
                {
                    new OperationValue { Value = "a", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-10) }
                }
            }
        };

        _mockRepository.Setup(r => r.GetWidget(widgetId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(widget);

        // Act
        var result = await _assembler.AssembleValue(widgetId, "d", CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }
}
