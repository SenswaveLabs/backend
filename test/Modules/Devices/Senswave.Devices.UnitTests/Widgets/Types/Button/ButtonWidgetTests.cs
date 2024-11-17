using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Button;

namespace Senswave.Devices.UnitTests.Widgets.Types.Button;

[Trait("Collection", "UnitTests")]
public class ButtonWidgetTests
{
    private readonly static List<OperationType> Types = [
        OperationType.IntegerValue,
        OperationType.NumberValue, 
        OperationType.TextValue, 
        OperationType.BooleanValue];

    public readonly static List<object[]> InvalidTypes = Types.GetOperationsObjectArrayExcept();

    [Theory]
    [MemberData(nameof(InvalidTypes))]
    public void OperationTypeIsNotAllowed(OperationType type)
    {
        // Arrange
        var widget = new ButtonWidget();

        // Act
        var supported = widget.IsOperationTypeSupported(type);

        // Assert
        Assert.False(supported);
    }
}
