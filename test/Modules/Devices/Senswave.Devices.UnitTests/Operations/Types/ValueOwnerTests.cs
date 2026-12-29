using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Operations.Types;

[Trait("Collection", "UnitTests")]
public class ValueOwnerTests : BaseOperationTest
{
    [Theory]
    [InlineData(OperationType.Boolean, "true")]
    [InlineData(OperationType.Integer, "12")]
    [InlineData(OperationType.Number, "12.5")]
    [InlineData(OperationType.Text, "text")]
    [InlineData(OperationType.HexColor, "#ABCDEF")]
    [InlineData(OperationType.Options, "1")]
    public void ValueBelongsToItsOperation(OperationType type, string payload)
    {
        // Arrange
        var entity = new Operation
        {
            DeviceId = Guid.NewGuid(),
            DataReferenceId = Guid.NewGuid(),
            Name = "TestOperation",
            Type = type,
            Configuration = new()
            {
                ["isJson"] = false,
                ["options"] = new JsonArray(new JsonObject { ["value"] = 1, ["name"] = "Option1" })
            }
        };
        var operation = factory.Create(entity).Data;

        // Act
        var processed = operation.ProcessPayload(payload);
        var created = operation.CreatePayload(processed.Data.Value.AsValue());

        // Assert
        Assert.Same(entity, processed.Data.Operation);
        Assert.Same(entity, created.Data.Value.Operation);
    }
}
