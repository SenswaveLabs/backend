using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Operations.Types.BooleanOperation;

[Trait("Collection", "UnitTests")]
public class OperationAssemblyTests : BaseBooleanOperationTest
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Assembled(bool input)
    {
        //Arrange
        var operation = Operation;
        var request = new JsonObject
        {
            ["value"]=input
        };
        var operationValue = new OperationValue
        {
            InternalValue = new JsonObject()
            {
                ["value"] = input
            }
        };

        //Act
        var value = processor.AssembleMessage(operation, request["value"]!);

        //Assert
        Assert.True(value.IsSuccess);
        Assert.Equal(input.ToString().ToLower(), value.Data.Payload);
        Assert.Equal(operationValue.Value.GetValueKind(), value.Data.Value.Value.GetValueKind());
    }

    [Theory]
    [InlineData("y")]
    public void FailedToAssemble(string input)
    {
        //Arrange
        var operation = new Operation()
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

        var request = new JsonObject
        {
            ["value"]=input
        };

        //Act
        var value = processor.AssembleMessage(operation, request["value"]!);

        //Assert
        Assert.True(value.IsFailure);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AssembledJson(bool input)
    {
        //Arrange
        var serializedOutput = JsonSerializer.Serialize(new JsonObject { ["value1234"] = input });
        var operation = JsonOperation;

        var request = new JsonObject
        {
            ["value"]=input
        };

        var operationValue = new OperationValue
        {
            InternalValue = new JsonObject()
            {
                ["value"] = input
            }
        };

        //Act
        var value = processor.AssembleMessage(operation, request["value"]!);

        // Assert
        Assert.True(value.IsSuccess);
        Assert.Equal(serializedOutput, value.Data.Payload);
        Assert.Equal(operationValue.Value.GetValueKind(), value.Data.Value.Value.GetValueKind());
    }

    [Theory]
    [InlineData("y")]
    public void FailedToAssembleJson(string input)
    {
        //Arrange
        var serializedOutput = JsonSerializer.Serialize(new JsonObject { ["value1234"] = input });
        var operation = JsonOperation;

        var request = new JsonObject
        {
            ["value"]=input
        };

        //Act
        var value = processor.AssembleMessage(operation, request["value"]!);

        //Assert
        Assert.True(value.IsFailure);
    }
}
