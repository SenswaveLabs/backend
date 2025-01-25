using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Operations.Types.NumberOperation;

public class BaseNumberTest : BaseOperationTest
{
    protected Operation Operation = new()
    {
        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["isJson"] = false,
        },
        Type = OperationType.NumberValue,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };

    protected Operation CommaOperation = new()
    {
        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["isJson"] = false,
            ["decimalSeparator"] = ","
        },
        Type = OperationType.NumberValue,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };

    protected Operation RangedOperation = new()
    {
        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["isJson"] = false,
            ["min"] = -100,
            ["max"] = 100,
        },
        Type = OperationType.NumberValue,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };

    protected Operation JsonOperation = new()
    {
        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["decimalSeparator"] = ".",
            ["jsonNames"] = new JsonArray("values"),
            ["isJson"] = true,
        },
        Type = OperationType.NumberValue,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };

    protected Operation JsonRangedOperation = new()
    {
        Id = Guid.NewGuid(),
        Configuration = new()
        {
            ["jsonNames"] = new JsonArray("detection"),
            ["isJson"] = true,
            ["min"] = -100,
            ["max"] = 100,
        },
        Type = OperationType.NumberValue,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
    };
}
