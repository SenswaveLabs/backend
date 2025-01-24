using System.Text.Json.Nodes;

namespace Senswave.Devices.UnitTests.Operations.Types.IntegerOperation;

[Trait("Collection", "UnitTests")]
public class ValidateConfigurationTests : BaseIntegerTest
{
    [Fact]
    public async Task ValidateConfiguration()
    {
        // Arrange
        var operation = Operation;

        // Act
        var result = await service.ValidateConfiguration(operation);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Data.Configuration["isJson"]!.GetValue<bool>());
    }

    [Fact]
    public async Task ValidateConfigurationRanged()
    {
        // Arrange
        var operation = RangedOperation;

        // Act
        var result = await service.ValidateConfiguration(operation);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(result.Data.Configuration["isJson"]!.GetValue<bool>());
        Assert.True(result.Data.Configuration["ranged"]!.GetValue<bool>());
        Assert.Equal(-100, result.Data.Configuration["min"]!.GetValue<int>());
        Assert.Equal(100, result.Data.Configuration["max"]!.GetValue<int>());
    }

    [Fact]
    public async Task ValidateConfigurationJson()
    {
        // Arrange
        var operation = JsonOperation;

        // Act
        var result = await service.ValidateConfiguration(operation);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data.Configuration["isJson"]!.GetValue<bool>());
    }

    [Fact]
    public async Task ValidateConfigurationRangedJson()
    {
        // Arrange
        var operation = JsonRangedOperation;

        // Act
        var result = await service.ValidateConfiguration(operation);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data.Configuration["ranged"]!.GetValue<bool>());
        Assert.Equal(-100, result.Data.Configuration["min"]!.GetValue<int>());
        Assert.Equal(100, result.Data.Configuration["max"]!.GetValue<int>());
    }

    [Theory]
    [InlineData("tolongfieldnametopersistindatbaseforoperation")]
    [InlineData("")]
    public async Task InvalidFieldNameInJsonOperation(string name)
    {
        // Arrange
        var tooLongConfigurationConfiguration = new JsonObject
        {
            ["jsonNames"] = new JsonArray("values", name),
            ["isJson"] = true
        };

        var operation = JsonOperation;
        operation.Configuration = tooLongConfigurationConfiguration;

        // Act
        var result = await service.ValidateConfiguration(operation);

        // Assert
        Assert.True(result.IsFailure);
    }


    [Fact]
    public async Task JsonConfigurationRequiresFieldNames()
    {
        // Arange
        var configuration = new JsonObject
        {
            ["isJson"] = true,
        };

        var operation = JsonOperation;
        operation.Configuration = configuration;

        //Act
        var validationResult = await service.ValidateConfiguration(operation);

        //Assert
        Assert.True(validationResult.IsFailure);
    }

    [Fact]
    public async Task OverflowInFieldsIsIgnored()
    {
        // Arange
        var operation = JsonOperation;
        operation.Configuration["overflow"] = new JsonArray("values", "true");

        //Act
        var validationResult = await service.ValidateConfiguration(operation);

        //Assert
        Assert.True(validationResult.IsSuccess);
        Assert.False(validationResult.Data.Configuration.ContainsKey("overflow"));
    }

    [Fact]
    public async Task TooMuchJsonNesting()
    {
        // Arange
        var operation = JsonOperation;
        operation.Configuration["jsonNames"] = new JsonArray("values", "true", "true", "true", "true", "true");

        //Act
        var validationResult = await service.ValidateConfiguration(operation);

        //Assert
        Assert.True(validationResult.IsFailure);
    }

    [Fact]
    public async Task MaximalJsonNesting()
    {
        // Arange
        var operation = JsonOperation;
        operation.Configuration["jsonNames"] = new JsonArray("values", "true", "true", "true", "true");

        //Act
        var validationResult = await service.ValidateConfiguration(operation);

        //Assert
        Assert.True(validationResult.IsSuccess);
        Assert.True(validationResult.Data.Configuration["jsonNames"]!.AsArray().Count == 5);
    }
}
