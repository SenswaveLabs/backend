using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Senswave.Devices.Domain.Devices.Options;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Infrastructure;
using Senswave.Devices.Infrastructure.Workers;
using Senswave.Integration.Devices.LastOperationValue;
using Senswave.Integration.Devices.LastOperationValues;
using Senswave.TestInfrastructure.Fixtures.Time;
using Senswave.TestInfrastructure.Helpers;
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
            .IncomingOperationActionProcessing(before.DataPointId!.Value, """{ "value": 21.5 }""", CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var after = await ReadOperation(operationId);
        Assert.Equal([21.5], after.Values);
        Assert.Equal(before.UpdatedAtUtc, after.UpdatedAtUtc);
    }

    [Fact]
    public async Task DeletingTheDataPointKeepsTheOperationAndItsValues()
    {
        // Arrange
        var operationId = await CreateNumberOperation();
        await SetOperationValue(operationId, 21.5, Now);
        var before = await ReadOperation(operationId);

        // Act
        using var scope = Factory.Server.Services.CreateScope();
        var deleted = await scope.ServiceProvider.GetRequiredService<DevicesContext>().DataPoints
            .Where(x => x.Id == before.DataPointId)
            .ExecuteDeleteAsync();

        // Assert
        Assert.Equal(1, deleted);
        var after = await ReadOperation(operationId);
        Assert.Null(after.DataPointId);
        Assert.Equal([21.5], after.Values);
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
    public async Task LastValuesHaveTheNewestValueOfEachOperationThatHasOne()
    {
        // Arrange
        var firstId = await CreateNumberOperation();
        var secondId = await CreateNumberOperation();
        var withoutValuesId = await CreateNumberOperation();
        await SetOperationValue(firstId, 2, Now);
        await SetOperationValue(firstId, 1, Now.AddMinutes(-5));
        await SetOperationValue(secondId, 3, Now);

        // Act
        using var scope = Factory.Server.Services.CreateScope();
        var response = await scope.ServiceProvider.GetRequiredService<IRequestClient<LastOperationValuesRequest>>()
            .GetResponse<LastOperationValuesResponse>(new LastOperationValuesRequest
            {
                OperationIds = [firstId, secondId, withoutValuesId, Guid.NewGuid()]
            });

        // Assert
        var lastValues = response.Message.LastValues;
        Assert.Equal(2, lastValues.Count);
        Assert.Equal(2, lastValues[firstId].GetValue<double>());
        Assert.Equal(3, lastValues[secondId].GetValue<double>());
    }

    [Theory]
    [InlineData(1, 100, new double[] { 1, 2 })]
    [InlineData(3, 100, new double[] { 1, 2, 20 })]
    [InlineData(1, 1, new double[] { 1 })]
    public async Task CleanupRemovesOldValuesAndValuesOverTheLimit(int minValues, int maxValues, double[] expected)
    {
        // Arrange
        var operationId = await CreateNumberOperation();
        await SetOperationValue(operationId, 1, Now);
        await SetOperationValue(operationId, 2, Now.AddDays(-13));
        await SetOperationValue(operationId, 20, Now.AddDays(-20));
        await SetOperationValue(operationId, 30, Now.AddDays(-30));

        // Act
        using var scope = Factory.Server.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IOperationCleanupRepository>();
        await repository.RemoveValuesOverLimit(operationId, maxValues, CancellationToken.None);
        await repository.RemoveOldValues(operationId, Now.AddDays(-14), minValues, CancellationToken.None);

        // Assert
        var after = await ReadOperation(operationId);
        Assert.Equal(expected, after.Values);
    }

    [Fact]
    public async Task CleanupKeepsTheLastValueOfASilentDevice()
    {
        // Arrange
        var operationId = await CreateNumberOperation();
        await SetOperationValue(operationId, 1, Now.AddDays(-60));
        await SetOperationValue(operationId, 2, Now.AddDays(-61));

        // Act
        using var scope = Factory.Server.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IOperationCleanupRepository>()
            .RemoveOldValues(operationId, Now.AddDays(-14), minValues: 1, CancellationToken.None);

        // Assert
        var after = await ReadOperation(operationId);
        Assert.Equal([1], after.Values);
    }

    [Fact]
    public async Task WorkerCleansAtMidnight()
    {
        // Arrange
        var options = new DevicesOptions();
        var operationId = await CreateNumberOperation();
        await AddValues(operationId, options.ValueHistory.MinValuesPerOperation + 2, Now.AddDays(-options.ValueHistory.RetentionDays - 1));
        var clock = new TestTimeProvider();
        clock.MoveToNextUtcDay(new TimeSpan(23, 59, 58));
        var midnight = clock.GetUtcNow().UtcDateTime.Date.AddDays(1);
        using var worker = new OperationValueCleanupWorker(
            Services.GetRequiredService<IServiceScopeFactory>(),
            Options.Create(options),
            clock,
            NullLogger<OperationValueCleanupWorker>.Instance);

        // Act
        await worker.StartAsync(CancellationToken.None);

        // Assert
        await Wait.Until(
            async _ => (await ReadOperation(operationId)).Values.Length == options.ValueHistory.MinValuesPerOperation,
            "only the newest values to be left",
            TimeSpan.FromSeconds(30));
        Assert.True(clock.GetUtcNow().UtcDateTime >= midnight);
        await worker.StopAsync(CancellationToken.None);
    }

    private async Task AddValues(Guid operationId, int count, DateTime newest)
    {
        using var scope = Factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        context.OperationValues.AddRange(Enumerable.Range(0, count).Select(i => new OperationValue
        {
            OperationId = operationId,
            Value = i,
            ProcessedAtUtc = newest.AddMinutes(-i)
        }));
        await context.SaveChangesAsync();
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
            .Include(x => x.Values)
            .AsNoTracking()
            .SingleAsync(x => x.Id == operationId);

        var values = operation.Values
            .OrderByDescending(value => value.ProcessedAtUtc)
            .Select(value => value.Value.GetValue<double>());

        return new(operation.DataPointId, operation.UpdatedAtUtc, [.. values]);
    }

    private sealed record OperationState(Guid? DataPointId, DateTime UpdatedAtUtc, double[] Values);
}
