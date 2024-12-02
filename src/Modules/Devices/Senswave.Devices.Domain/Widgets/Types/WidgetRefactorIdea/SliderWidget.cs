//using Senswave.Abstractions.Resulting;
//using Senswave.Devices.Domain.Operations.Enums;
//using Senswave.Devices.Domain.Operations.Repositories;
//using Senswave.Devices.Domain.Widgets.Entities;
//using System.Text.Json.Nodes;

//namespace Senswave.Devices.Domain.Widgets.Types.Slider;

//public class SliderWidget(Widget widget, IOperationQueryRepository repository) : IWidget
//{
//    public Widget Widget { get; init; } = widget;

//    public bool IsOperationTypeSupported(OperationType operationType)
//        => AllowedOperationTypes().Contains(operationType);

//    public List<OperationType> AllowedOperationTypes() => [
//        OperationType.IntegerValue,
//        OperationType.NumberValue
//    ];

//    public Task<string> Action(string incomingValue)
//    {
//        Validate incoming value ?
//        return incomingValue;
//    }

//    public async Task<JsonObject> Display()
//    {
//        var operation = await repository.GetOperation(OperationI);

//        var lastValue = operation.OperationValues
//            .OrderByDescending(x => x.ProcessedAtUtc)
//            .FirstOrDefault();

//        return new()
//        {
//            ["current"] = lastValue?.Value ?? null
//        };
//    }

//    public static Task<Result<SliderWidget>> Create(Widget widget, IOperationQueryRepository repository)
//    {
//        Create and validate widget
//        if (widget.Operation is null)
//            throw new ArgumentNullException(nameof(widget.Operation));

// TODO: it should verify if the operation is correct for this type of widget

//        return new SliderWidget(widget, repository);
//    }

//    public static async Task<Result<SliderWidget>> Build(Guid widgetId, ISliderRepository sliderRepository, CancellationToken cancellationToken)
//    {
//        var widget = await sliderRepository.Load(widgetId);
//    }
//}
