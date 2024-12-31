using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Widgets.Types.Switch;
using Senswave.Devices.Domain.Operations.Extensions;

namespace Senswave.Devices.UnitTests.Widgets.Types.Switch;

[Trait("Collection", "UnitTests")]
public class SwitchWidgetTests
{
    public static List<object[]> InvalidTypes = OperationType.BooleanValue.GetOperationsObjectArrayExcept();

    [Theory]
    [MemberData(nameof(InvalidTypes))]
    public void OperationTypeIsNotAllowed(OperationType type)
    {
        // Arrange
        var widget = new SwitchWidget();

        // Act
        var supported = widget.IsOperationTypeSupported(type);

        // Assert
        Assert.False(supported);
    }
}
