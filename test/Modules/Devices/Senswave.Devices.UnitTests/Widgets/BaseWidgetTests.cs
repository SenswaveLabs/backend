using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Factory;
using Senswave.Devices.Domain.Widgets.Repositories;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Widgets;

public abstract class BaseWidgetTests
{
    public OperationFactory operationFactory;

    public WidgetFactory widgetFactory;

    public Mock<IWidgetQueryRepository> widgetQueryRepository;

    protected BaseWidgetTests()
    {
        var operationFactoryLogger = new Mock<ILogger<OperationFactory>>();
        var operationLogger = new Mock<ILogger<IOperation>>();
        operationFactory = new OperationFactory(operationLogger.Object, operationFactoryLogger.Object);

        widgetQueryRepository = new Mock<IWidgetQueryRepository>();
        var widgetLogger = new Mock<ILogger<WidgetFactory>>();
        widgetFactory = new WidgetFactory(operationFactory, widgetQueryRepository.Object, widgetLogger.Object);
    }


    protected async Task<Result> BaseValidationTest(Widget widget)
    {
        //Arrange
        widgetQueryRepository.Setup(x => x.GetWidgetWithOperation(widget.Id, default))
            .ReturnsAsync(widget);

        // Act
        var createdWidget = await widgetFactory.Create(widget.Id, default);
        var result = await createdWidget.Data.Validate();

        return result;
    }

    protected Widget BooleanWidget(object value) => new()
    {
        Id = Guid.NewGuid(),
        Name = "TestWidget",
        Type = WidgetType.Button,
        Enabled = true,
        Configuration = new()
        {
            ["value"] = JsonValue.Create(value)
        },

        Operation = BoleanOperation,
        OperationId = Guid.NewGuid(),
    };

    protected Operation BoleanOperation = new()
    {
        DataReferenceId = Guid.NewGuid(),
        DeviceId = Guid.NewGuid(),

        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["jsonNames"] = new JsonArray("slider"),
            ["isJson"] = true,
        },
        Name = "TestOperation",
        Type = OperationType.BooleanValue,
    };

    protected Widget NumberRanngedWidget(object value) => new()
    {
        Id = Guid.NewGuid(),
        Name = "TestWidget",
        Type = WidgetType.Button,
        Enabled = true,
        Configuration = new()
        {
            ["value"] = JsonValue.Create(value)
        },
        Operation = NumberRangedOperation,
        OperationId = Guid.NewGuid(),
    };

    protected Operation NumberRangedOperation = new()
    {
        DataReferenceId = Guid.NewGuid(),
        DeviceId = Guid.NewGuid(),

        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["jsonNames"] = new JsonArray("slider"),
            ["isJson"] = true,
            ["min"] = -100.0,
            ["max"] = 100.0,
        },
        Name = "TestOperation",
        Type = OperationType.NumberValue,
    };

    protected Widget IntegerRangedWidget(object value) => new()
    {
        Id = Guid.NewGuid(),
        Name = "TestWidget",
        Type = WidgetType.Button,
        Enabled = true,
        Configuration = new()
        {
            ["value"] = JsonValue.Create(value)
        },
        Operation = IntegerRangedOperation,
        OperationId = IntegerRangedOperation.Id
    };

    protected Operation IntegerRangedOperation = new()
    {
        DataReferenceId = Guid.NewGuid(),
        DeviceId = Guid.NewGuid(),

        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["jsonNames"] = new JsonArray("slider"),
            ["isJson"] = true,
            ["min"] = -100,
            ["max"] = 100,
        },
        Name = "TestOperation",
        Type = OperationType.IntegerValue,
    };
}
