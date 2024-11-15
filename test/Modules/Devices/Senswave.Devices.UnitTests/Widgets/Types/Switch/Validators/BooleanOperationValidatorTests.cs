using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Button;

namespace Senswave.Devices.UnitTests.Widgets.Types.Switch.Validators;

[Trait("Collection", "UnitTests")]
public class BooleanOperationValidatorTests
{
    [Fact]
    public void BooleanOperationIsAllowed()
    {
        // Arrange
        var widget = new ButtonWidget();

        // Act
        var supported = widget.IsOperationTypeSupported(OperationType.BooleanValue);

        // Assert
        Assert.True(supported);
    }
}
