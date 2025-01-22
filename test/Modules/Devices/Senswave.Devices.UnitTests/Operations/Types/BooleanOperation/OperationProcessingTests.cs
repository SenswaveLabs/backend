namespace Senswave.Devices.UnitTests.Operations.Types.BooleanOperation;

[Trait("Collection", "UnitTests")]
public class OperationProcessingTests : BaseBooleanOperationTest
{
    [Theory]
    [InlineData("false", JsonValueKind.False)]
    [InlineData("true", JsonValueKind.True)]
    public void Processing(string payload, JsonValueKind expected)
    {
        // Arrange
        var operation = Operation;

        // Act
        var result = processor.ProcessMessage(operation, payload);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Data.Value.GetValueKind());
    }

    [Theory]
    [InlineData("\"false\"")]
    [InlineData("\"true\"")]
    [InlineData("\"xyz\"")]
    [InlineData("xyz")]
    public void FailedProcessing(string payload)
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var result = processor.ProcessMessage(operation, payload);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData("{\"value1234\": false, \"Value\": \"off\"}", JsonValueKind.False)]
    [InlineData("{\"value1234\": true, \"Value\": \"off\"}", JsonValueKind.True)]
    public void ProcessingJson(string jsonPayload, JsonValueKind expected)
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var result = processor.ProcessMessage(operation, jsonPayload);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Data.Value.GetValueKind());
    }


    [Theory]
    [InlineData("{\"value1234\": \"false\", \"Value\": \"off\"}")]
    [InlineData("{\"value1234\": \"true\"}")]
    [InlineData("{\"value\": true}")]
    public void FailedProcessingJson(string jsonPayload)
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var result = processor.ProcessMessage(operation, jsonPayload);

        // Assert
        Assert.False(result.IsSuccess);
    }
}
