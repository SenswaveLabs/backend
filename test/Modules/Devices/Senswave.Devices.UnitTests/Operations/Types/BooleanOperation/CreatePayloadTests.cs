using Senswave.Devices.Domain.Operations.ValueObjects;
using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Operations.Types.BooleanOperation;

[Trait("Collection", "UnitTests")]
public class CreatePayloadTests : BaseBooleanTest
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CreatePayload(bool input)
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
        var operatinImplementation = factory.Create(operation);
        var value = operatinImplementation.Data.CreatePayload(request["value"]!);

        //Assert
        Assert.True(value.IsSuccess);
        Assert.Equal(input.ToString().ToLower(), value.Data.Payload);
        Assert.Equal(operationValue.Value.GetValueKind(), value.Data.Value.Value.GetValueKind());
    }

    [Theory]
    [InlineData("y")]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData("1")]
    public void FailedToCreatePayload(object input)
    {
        //Arrange
        var operation = Operation;

        var request = new JsonObject
        {
            ["value"]=JsonValue.Create(input)
        };

        //Act
        var operatinImplementation = factory.Create(operation);
        var value = operatinImplementation.Data.CreatePayload(request["value"]!);

        //Assert
        Assert.True(value.IsFailure);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CreatePayloadJson(bool input)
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
        var operatinImplementation = factory.Create(operation);
        var value = operatinImplementation.Data.CreatePayload(request["value"]!);

        // Assert
        Assert.True(value.IsSuccess);
        Assert.Equal(serializedOutput, value.Data.Payload);
        Assert.Equal(operationValue.Value.GetValueKind(), value.Data.Value.Value.GetValueKind());
    }

    [Theory]
    [InlineData("y")]
    public void FailedToCreatePayloadJson(string input)
    {
        //Arrange
        var serializedOutput = JsonSerializer.Serialize(new JsonObject { ["value1234"] = input });
        var operation = JsonOperation;

        var request = new JsonObject
        {
            ["value"]=input
        };

        //Act
        var operatinImplementation = factory.Create(operation);
        var value = operatinImplementation.Data.CreatePayload(request["value"]!);

        //Assert
        Assert.True(value.IsFailure);
    }
}
