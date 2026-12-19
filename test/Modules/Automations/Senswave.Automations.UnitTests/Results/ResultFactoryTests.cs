using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Results;
using System.Text.Json.Nodes;
using Xunit;

namespace Senswave.Automations.UnitTests.Results;

[Trait("Collection", "UnitTests")]
public class ResultFactoryTests
{
    private static readonly ResultFactory Factory = new();

    [Theory]
    [InlineData(ResultType.Invalid)]
    [InlineData(ResultType.Empty)]
    public void RejectsUnknownTypes(ResultType type)
    {
        var entity = new AutomationResult { Type = type, OperationId = Guid.NewGuid(), Configuration = new JsonObject { ["value"] = 1 } };
        Assert.True(Factory.Create(entity).IsFailure);
    }

    [Fact]
    public void RejectsNonScalarValue()
    {
        var entity = new AutomationResult
        {
            Type = ResultType.Operation,
            OperationId = Guid.NewGuid(),
            Configuration = new JsonObject { ["value"] = new JsonArray(1, 2) }
        };
        Assert.True(Factory.Create(entity).IsFailure);
    }

    [Fact]
    public async Task InitializesValidResult()
    {
        var operationId = Guid.NewGuid();
        var result = await Factory.TryInitialize(ResultType.Operation, operationId,
            new JsonObject { ["value"] = false }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var entity = result.Data.ToEntity();
        Assert.Equal(ResultType.Operation, entity.Type);
        Assert.Equal(operationId, entity.OperationId);
        Assert.False(entity.Configuration["value"]!.GetValue<bool>());
    }

    [Fact]
    public async Task InitializeFailsWithoutOperation()
    {
        var result = await Factory.TryInitialize(ResultType.Operation, null,
            new JsonObject { ["value"] = false }, CancellationToken.None);
        Assert.True(result.IsFailure);
    }
}
