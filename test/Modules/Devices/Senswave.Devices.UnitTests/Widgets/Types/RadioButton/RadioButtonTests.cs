using Senswave.Devices.Application.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;

namespace Senswave.Devices.UnitTests.Widgets.Types.RadioButton;

public class RadioButtonTests
{
    private readonly static List<OperationType> Types = [
        OperationType.IntegerValue,
        OperationType.NumberValue,
        OperationType.TextValue];

    public readonly static List<object[]> InvalidTypes = Types.GetOperationsObjectArrayExcept();

    [Theory]
    [MemberData(nameof(InvalidTypes))]
    public void OperationTypeIsNotAllowed(OperationType type)
    {
        // Arrange
        var widget = new RadioButtonWidget();

        // Act
        var supported = widget.IsOperationTypeSupported(type);

        // Assert
        Assert.False(supported);
    }
}
