using Microsoft.Extensions.Logging;
using Moq;
using Senswave.Devices.Application.Widgets.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Types.Switch;
using System.Text.Json;

namespace Senswave.Devices.UnitTests.Widgets.Types.Switch;

[Trait("Collection", "UnitTests")]
public class SwitchWidgetValueAssemblerTests
{
    private readonly Mock<IWidgetQueryRepository> _mockRepository;
    private readonly Mock<ILogger<WidgetValueAssembler>> _mockLogger;
    private readonly WidgetValueAssembler _assembler;

    public SwitchWidgetValueAssemblerTests()
    {
        _mockRepository = new Mock<IWidgetQueryRepository>();
        _mockLogger = new Mock<ILogger<WidgetValueAssembler>>();
        _assembler = new WidgetValueAssembler(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task SwitchWidgetReturnsSuccess()
    {
        // Arrange
        Guid widgetId = Guid.NewGuid();
        var widgetConfig = JsonSerializer.Serialize(new SwitchWidget { });

        var widget = new Widget
        {
            Id = widgetId,
            Type = WidgetType.Switch,
            WidgetConfiguration = widgetConfig,
            Operation = new Operation
            {
                OperationValues = new List<OperationValue>
                {
                    new OperationValue { Value = "true", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-10) }
                }
            }
        };

        _mockRepository.Setup(r => r.GetWidget(widgetId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(widget);

        // Act
        var result = await _assembler.AssembleValue(widgetId, "", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("false", result.Data);
    }

    [Fact]
    public async Task SwitchWidgetReturnsTrueOnInitial()
    {
        // Arrange
        Guid widgetId = Guid.NewGuid();
        var widgetConfig = JsonSerializer.Serialize(new SwitchWidget { });

        var widget = new Widget
        {
            Id = widgetId,
            Type = WidgetType.Switch,
            WidgetConfiguration = widgetConfig,
            Operation = new Operation
            {
                OperationValues = []
            }
        };

        _mockRepository.Setup(r => r.GetWidget(widgetId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(widget);

        // Act
        var result = await _assembler.AssembleValue(widgetId, "", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("true", result.Data);
    }

    [Fact]
    public async Task SwitchWidgetUsesStoredValues()
    {
        // Arrange
        Guid widgetId = Guid.NewGuid();
        var widgetConfig = JsonSerializer.Serialize(new SwitchWidget { });

        var widget = new Widget
        {
            Id = widgetId,
            Type = WidgetType.Switch,
            WidgetConfiguration = widgetConfig,
            Operation = new Operation
            {
                OperationValues = new List<OperationValue>
                {
                    new OperationValue { Value = "false", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-5) },
                    new OperationValue { Value = "true", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-10) },
                    new OperationValue { Value = "true", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-15) },
                    new OperationValue { Value = "true", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-25) }
                }
            }
        };

        _mockRepository.Setup(r => r.GetWidget(widgetId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(widget);

        // Act
        var result = await _assembler.AssembleValue(widgetId, "", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("true", result.Data);
    }

    [Fact]
    public async Task SwitchWidgetUsesIncomingValueInsteadOfStored()
    {
        // Arrange
        Guid widgetId = Guid.NewGuid();
        var widgetConfig = JsonSerializer.Serialize(new SwitchWidget { });

        var widget = new Widget
        {
            Id = widgetId,
            Type = WidgetType.Switch,
            WidgetConfiguration = widgetConfig,
            Operation = new Operation
            {
                OperationValues = new List<OperationValue>
                {
                    new OperationValue { Value = "true", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-10) }
                }
            }
        };

        _mockRepository.Setup(r => r.GetWidget(widgetId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(widget);

        // Act
        var result = await _assembler.AssembleValue(widgetId, "true", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("true", result.Data);
    }
}
