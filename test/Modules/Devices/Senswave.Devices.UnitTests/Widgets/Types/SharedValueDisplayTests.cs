using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Widgets.Types;

[Trait("Collection", "UnitTests")]
public class SharedValueDisplayTests : BaseWidgetTests
{
    [Theory]
    [InlineData(WidgetType.Color)]
    [InlineData(WidgetType.Display)]
    [InlineData(WidgetType.Radio)]
    [InlineData(WidgetType.Slider)]
    [InlineData(WidgetType.Switch)]
    [InlineData(WidgetType.TimeSeriesGraph)]
    public async Task TwoWidgetsCanShowTheSameValue(WidgetType type)
    {
        // Arrange
        var operation = GetOperation(type);
        var first = CreateWidget(type, operation);
        var second = CreateWidget(type, operation);
        widgetQueryRepository.Setup(x => x.GetWidgetsWithOperation(It.IsAny<List<Guid>>(), default))
            .ReturnsAsync([first, second]);
        var widgets = await widgetFactory.Create([first.Id, second.Id], default);

        // Act
        var displays = await Task.WhenAll(widgets.Data.Select(widget => widget.ToDisplay()));

        // Assert
        Assert.Equal(2, displays.Length);
        Assert.All(displays, display => Assert.NotNull(display.Configuration["runtime"]));
    }

    private Operation GetOperation(WidgetType type) => type switch
    {
        WidgetType.Color => HexColorOperation,
        WidgetType.Radio => OptionsOperation,
        WidgetType.Switch => BooleanOperation,
        _ => NumberRangedOperation
    };

    private static Widget CreateWidget(WidgetType type, Operation operation) => new()
    {
        Name = "TestWidget",
        Type = type,
        Configuration = type switch
        {
            WidgetType.Display => new() { ["unit"] = "%" },
            WidgetType.Radio => new() { ["options"] = new JsonArray() },
            WidgetType.Slider => new() { ["step"] = 1 },
            WidgetType.TimeSeriesGraph => new() { ["displayUnit"] = "%", ["displayType"] = "lines" },
            _ => []
        },
        Operation = operation,
        OperationId = operation.Id
    };
}
