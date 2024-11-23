using Senswave.Devices.Application.Widgets.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.ValueObjects;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Types.Button;

namespace Senswave.Devices.UnitTests.Widgets.Types.Button;

[Trait("Collection", "UnitTests")]
public class ButtonWidgetValueAssemblerTests
{
    private readonly Mock<IWidgetQueryRepository> _mockRepository;
    private readonly Mock<ILogger<WidgetValueAssembler>> _mockLogger;
    private readonly WidgetValueAssembler _assembler;

    public ButtonWidgetValueAssemblerTests()
    {
        _mockRepository = new Mock<IWidgetQueryRepository>();
        _mockLogger = new Mock<ILogger<WidgetValueAssembler>>();
        _assembler = new WidgetValueAssembler(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task ValidButtonWidgetReturnsSuccess()
    {
        // Arrange
        Guid widgetId = Guid.NewGuid();
        var widgetConfig = JsonSerializer.Serialize(new ButtonWidget { Value = "ButtonValue" });

        var widget = new Widget
        {
            Id = widgetId,
            Type = WidgetType.Button,
            WidgetConfiguration = widgetConfig,
            Operation = new Operation
            {
                OperationValues = new List<OperationValue>
                {
                    new OperationValue { Value = "PreviousValue", ProcessedAtUtc = DateTime.UtcNow.AddMinutes(-10) }
                }
            }
        };

        _mockRepository.Setup(r => r.GetWidget(widgetId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(widget);

        // Act
        var result = await _assembler.AssembleValue(widgetId, "InputValue", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("ButtonValue", result.Data);
    }

    [Fact]
    public async Task DeserializationFailureReturnsFailure()
    {
        // Arrange
        Guid widgetId = Guid.NewGuid();
        var widget = new Widget
        {
            Id = widgetId,
            Type = WidgetType.Button,
            WidgetConfiguration = "{ invalid json }",
            Operation = new Operation { OperationValues = new List<OperationValue>() }
        };

        _mockRepository.Setup(r => r.GetWidget(widgetId, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(widget);

        // Act
        var result = await _assembler.AssembleValue(widgetId, "InputValue", CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }
}

