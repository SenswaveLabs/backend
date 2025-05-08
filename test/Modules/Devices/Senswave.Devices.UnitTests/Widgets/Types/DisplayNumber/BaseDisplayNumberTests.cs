using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;

namespace Senswave.Devices.UnitTests.Widgets.Types.DisplayNumber;

public abstract class BaseDisplayNumberTests : BaseWidgetTests
{
    protected Widget NumberRangedWidget => new()
    {
        Id = Guid.NewGuid(),
        Name = "TestWidget",
        Type = WidgetType.DisplayNumber,
        Enabled = true,
        Configuration = new()
        {
            ["unit"] = "%"
        },
        Operation = NumberRangedOperation,
        OperationId = Guid.NewGuid(),
    };

    protected Widget IntegerRangedWidget => new()
    {
        Id = Guid.NewGuid(),
        Name = "TestWidget",
        Type = WidgetType.DisplayNumber,
        Enabled = true,
        Configuration = new()
        {
            ["unit"] = "°C"
        },
        Operation = IntegerRangedOperation,
        OperationId = IntegerRangedOperation.Id
    };
}
