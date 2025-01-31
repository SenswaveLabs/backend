namespace Senswave.Devices.UnitTests.Operations.Types.BooleanOperation;

[Trait("Collection", "UnitTests")]
public class ProcessPayloadTests : BaseBooleanTest
{
    [Theory]
    [InlineData("false", JsonValueKind.False)]
    [InlineData("true", JsonValueKind.True)]
    public void ProcessPayload(string payload, JsonValueKind expected)
    {
        // Arrange
        var operation = Operation;

        // Act
        var operatinImplementation = factory.Create(operation);
        var result = operatinImplementation.Data.ProcessPayload(payload);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Data.Value.GetValueKind());
    }

    [Theory]
    [InlineData("\"false\"")]
    [InlineData("\"true\"")]
    [InlineData("\"xyz\"")]
    [InlineData("xyz")]
    public void FailedToProcessPayload(string payload)
    {
        // Arrange
        var operation = Operation;

        // Act
        var operatinImplementation = factory.Create(operation);
        var result = operatinImplementation.Data.ProcessPayload(payload);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData("{\"value1234\": false, \"Value\": \"off\"}", JsonValueKind.False)]
    [InlineData("{\"value1234\": true, \"Value\": \"off\"}", JsonValueKind.True)]
    public void ProcessPayloadJson(string jsonPayload, JsonValueKind expected)
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var operatinImplementation = factory.Create(operation);
        var result = operatinImplementation.Data.ProcessPayload(jsonPayload);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Data.Value.GetValueKind());
    }


    [Theory]
    [InlineData("{\"value1234\": \"false\", \"Value\": \"off\"}")]
    [InlineData("{\"value1234\": \"true\"}")]
    [InlineData("{\"value\": true}")]
    public void FailedToProcessPayloadJson(string jsonPayload)
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var operatinImplementation = factory.Create(operation);
        var result = operatinImplementation.Data.ProcessPayload(jsonPayload);

        // Assert
        Assert.False(result.IsSuccess);
    }
}
