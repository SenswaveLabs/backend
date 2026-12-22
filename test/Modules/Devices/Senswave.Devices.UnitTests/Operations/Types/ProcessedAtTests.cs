using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.UnitTests.Operations.Types;

/// <summary>
/// The processed date of a value decides whether a device looks online, so it must come from the
/// clock of the host.
/// </summary>
[Trait("Collection", "UnitTests")]
public class ProcessedAtTests : BaseOperationTest
{
    public static TheoryData<OperationType, string> Payloads => new()
    {
        { OperationType.Boolean, "true" },
        { OperationType.Integer, "12" },
        { OperationType.Number, "12.5" },
        { OperationType.Text, "text" },
        { OperationType.HexColor, "#ABCDEF" },
    };

    [Theory]
    [MemberData(nameof(Payloads))]
    public void ProcessedValueTakesTheClockTime(OperationType type, string payload)
    {
        // Arrange
        var operation = factory.Create(CreateOperation(type)).Data;
        time.Advance(TimeSpan.FromHours(3));

        // Act
        var result = operation.ProcessPayload(payload);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(time.GetUtcNow().UtcDateTime, result.Data.ProcessedAtUtc);
    }

    [Theory]
    [MemberData(nameof(Payloads))]
    public void CreatedValueTakesTheClockTime(OperationType type, string payload)
    {
        // Arrange
        var operation = factory.Create(CreateOperation(type)).Data;
        var value = operation.ProcessPayload(payload).Data.Value.AsValue();
        time.Advance(TimeSpan.FromHours(3));

        // Act
        var result = operation.CreatePayload(value);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(time.GetUtcNow().UtcDateTime, result.Data.Value.ProcessedAtUtc);
    }

    private static Operation CreateOperation(OperationType type) => new()
    {
        Id = Guid.NewGuid(),
        DeviceId = Guid.NewGuid(),
        DataReferenceId = Guid.NewGuid(),
        Name = "TestOperation",
        Type = type,
        Configuration = new() { ["isJson"] = false },
    };
}
