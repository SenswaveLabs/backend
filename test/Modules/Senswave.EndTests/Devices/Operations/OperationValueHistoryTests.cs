using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Infrastructure;
using Senswave.Integration.Devices.LastOperationValue;
using Senswave.TestInfrastructure.TestEnvironments.Base;

namespace Senswave.EndTests.Devices.Operations;

[Trait("Collection", "EndTest")]
public class OperationValueHistoryTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    private static readonly DateTime Now = DateTime.UtcNow;

    [Fact]
    public async Task IncomingValueIsSavedWithoutChangingTheOperation()
    {
        // Arrange
        var operationId = await CreateNumberOperation();
        var before = await ReadOperation(operationId);

        // Act
        using var scope = Factory.Server.Services.CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<IOperationActionService>()
            .IncomingOperationActionProcessing(before.SubscriptionId, """{ "value": 21.5 }""", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var after = await ReadOperation(operationId);
        Assert.Equal([21.5], after.Values);
        Assert.Equal(before.UpdatedAtUtc, after.UpdatedAtUtc);
    }

    [Fact]
    public async Task LastValueIsTheNewestByTime()
    {
        // Arrange
        var operationId = await CreateNumberOperation();
        await SetOperationValue(operationId, 2, Now);
        await SetOperationValue(operationId, 1, Now.AddMinutes(-5));

        // Act
        using var scope = Factory.Server.Services.CreateScope();
        var response = await scope.ServiceProvider.GetRequiredService<IRequestClient<LastOperationValueRequest>>()
            .GetResponse<LastOperationValueResponse>(new LastOperationValueRequest { OperationId = operationId });

        // Assert
        Assert.True(response.Message.IsSuccess);
        Assert.Equal(2, response.Message.LastValue.GetValue<double>());
    }

    [Fact]
    public async Task LastValueFailsWhenOperationHasNoValues()
    {
        // Arrange
        var operationId = await CreateNumberOperation();

        // Act
        using var scope = Factory.Server.Services.CreateScope();
        var response = await scope.ServiceProvider.GetRequiredService<IRequestClient<LastOperationValueRequest>>()
            .GetResponse<LastOperationValueResponse>(new LastOperationValueRequest { OperationId = operationId });

        // Assert
        Assert.True(response.Message.IsFailure);
    }

    [Fact]
    public async Task SavingKeepsTheConfiguredNumberOfValues()
    {
        // Arrange
        var operationId = await CreateNumberOperation();
        var subscriptionId = (await ReadOperation(operationId)).SubscriptionId;

        for (var i = 1; i <= 4; i++)
            await SetOperationValue(operationId, i, Now.AddMinutes(-i));

        // Act
        using var scope = Factory.Server.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IOperationActionService>()
            .IncomingOperationActionProcessing(subscriptionId, """{ "value": 21.5 }""", CancellationToken.None);

        // Assert
        var after = await ReadOperation(operationId);
        Assert.Equal([21.5, 1, 2, 3], after.Values);
    }

    private async Task<Guid> CreateNumberOperation()
    {
        var homeId = await PostHomeWithBroker();
        var deviceId = await PostDevice(homeId);

        return await PostNumberOperation(deviceId);
    }

    private async Task<OperationState> ReadOperation(Guid operationId)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var operation = await scope.ServiceProvider.GetRequiredService<DevicesContext>().Operations
            .Include(x => x.DataReference)
            .Include(x => x.Values)
            .AsNoTracking()
            .SingleAsync(x => x.Id == operationId);

        var values = operation.Values
            .OrderByDescending(value => value.ProcessedAtUtc)
            .Select(value => value.Value.GetValue<double>());

        return new(operation.DataReference!.DataSourceDataReferenceId, operation.UpdatedAtUtc, [.. values]);
    }

    private sealed record OperationState(Guid SubscriptionId, DateTime UpdatedAtUtc, double[] Values);
}
