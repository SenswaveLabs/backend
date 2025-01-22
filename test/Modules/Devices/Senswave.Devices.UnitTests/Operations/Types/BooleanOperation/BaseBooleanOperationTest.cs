using Senswave.Devices.Application.Operations.Services;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Services;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Operations.Types.BooleanOperation;

public class BaseBooleanOperationTest
{
    protected readonly IOperationService processor;

    public BaseBooleanOperationTest()
    {
        var logger = Mock.Of<ILogger<IOperationService>>();
        processor = new OperationService(logger);
    }

    protected Operation Operation = new()
    {
        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["isJson"] = false,
        },
        Type = OperationType.BooleanValue,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };

    protected Operation JsonOperation = new()
    {
        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["jsonNames"] = new JsonArray("value1234"),
            ["isJson"] = true,
        },
        Type = OperationType.BooleanValue,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };
}
