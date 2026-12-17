namespace Senswave.Devices.UnitTests.Operations.Types.OptionOperation;

[Trait("Collection", "UnitTests")]
public class ProcessPayloadTests : BaseOptionTest
{
    [Theory]
    [InlineData("Value", "Option1")]
    [InlineData("12.31", "Option2")]
    [InlineData("12,31", "Option2")]
    [InlineData("1", "Option3")]
    [InlineData("true", "Option4")]
    public void ValidPayload(string payload, string expectedOptionName)
    {
        // Arrange
        var operation = Operation;

        // Act
        var operatinImplementation = factory.Create(operation).Data;
        var result = operatinImplementation.ProcessPayload(payload);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedOptionName, result.Data.Value.ToString());
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("12345")]
    [InlineData("false")]
    [InlineData("12.315")]
    [InlineData("12,315")]
    public void InvalidPayload(string payload)
    {
        // Arrange
        var operation = Operation;

        // Act
        var operatinImplementation = factory.Create(operation).Data;
        var result = operatinImplementation.ProcessPayload(payload);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"values\": \"Value\"}", "Option1")]
    [InlineData(/*lang=json,strict*/ "{\"values\": 12.31}", "Option2")]
    [InlineData(/*lang=json,strict*/ "{\"values\": 1}", "Option3")]
    [InlineData(/*lang=json,strict*/ "{\"values\": true}", "Option4")]
    public void ValidJsonPayload(string jsonPayload, string expectedOptionName)
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var operatinImplementation = factory.Create(operation).Data;
        var result = operatinImplementation.ProcessPayload(jsonPayload);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expectedOptionName, result.Data.Value.ToString());
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"values\": \"Option1\"}")]
    [InlineData(/*lang=json,strict*/ "{\"values\": 123.45}")]
    [InlineData(/*lang=json,strict*/ "{\"values\": false}")]
    [InlineData(/*lang=json,strict*/ "{\"values\": null}")]
    public void InvalidJsonPayload(string jsonPayload)
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var operatinImplementation = factory.Create(operation).Data;
        var result = operatinImplementation.ProcessPayload(jsonPayload);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData("Option1")]
    [InlineData("Option2")]
    public void InvalidPrimitiveNameInsteadOfValue(string payload)
    {
        // Arrange
        var operation = Operation;

        // Act
        var operatinImplementation = factory.Create(operation).Data;
        var result = operatinImplementation.ProcessPayload(payload);

        // Assert
        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"wrongKey\": \"Value\"}")]
    [InlineData(/*lang=json,strict*/ "{\"other\": 1}")]
    public void InvalidJsonKey(string jsonPayload)
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var operatinImplementation = factory.Create(operation).Data;
        var result = operatinImplementation.ProcessPayload(jsonPayload);

        // Assert
        Assert.False(result.IsSuccess);
    }
}
