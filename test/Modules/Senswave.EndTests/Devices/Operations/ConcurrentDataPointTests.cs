using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Infrastructure;
using Senswave.TestInfrastructure.Helpers;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using System.Text.Json.Nodes;

namespace Senswave.EndTests.Devices.Operations;

[Trait("Collection", "EndTest")]
public class ConcurrentDataPointTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateIsConflictWhenAnotherDeviceTakesTheDataPoint(bool leftover)
    {
        // Arrange
        var client = await AuthorizedUser();
        var (broker, device, otherOperation) = await TestInitialize();
        var operation = await PostBooleanOperation(device);
        var dataPointId = await PrepareSubscribtion(broker);

        if (leftover)
            await AddLeftoverDataPoint(device, dataPointId);

        var request = new JsonObject { ["dataPointId"] = dataPointId };

        // Act
        var responses = await SendDuring(
            context => Take(context, dataPointId, otherOperation),
            () => client.PatchAsync($"{Paths.OperationsPath}/{operation}", request.Serialize()));

        // Assert
        await AssertTakenByOtherDevice(Assert.Single(responses), dataPointId, otherOperation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CreateIsConflictWhenAnotherDeviceTakesTheDataPoint(bool leftover)
    {
        // Arrange
        var client = await AuthorizedUser();
        var (broker, device, otherOperation) = await TestInitialize();
        var topic = $"test/{Guid.NewGuid()}";
        var dataPointId = await PrepareSubscribtion(broker, topic);

        if (leftover)
            await AddLeftoverDataPoint(device, dataPointId);

        var request = new JsonObject
        {
            ["deviceId"] = device,
            ["name"] = "jack",
            ["type"] = "Boolean",
            ["configuration"] = new JsonObject { ["jsonNames"] = new JsonArray("value"), ["isJson"] = true },
            ["topic"] = topic
        };

        // Act
        var responses = await SendDuring(
            context => Take(context, dataPointId, otherOperation),
            () => client.PostAsync(Paths.OperationsPath, request.Serialize()));

        // Assert
        await AssertTakenByOtherDevice(Assert.Single(responses), dataPointId, otherOperation);
    }

    [Fact]
    public async Task OperationsCanSwapDataPoints()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (_, device, _) = await TestInitialize();
        var first = await PostBooleanOperation(device);
        var second = await PostBooleanOperation(device);
        var firstDataPoint = await GetDataPointId(first);
        var secondDataPoint = await GetDataPointId(second);
        Guid[] operations = [first, second];

        // Act: the locked operations stop both requests before either of them can finish
        var responses = await SendDuring(
            context => context.Database.ExecuteSqlAsync(
                $@"SELECT 1 FROM ""Devices"".""Operations"" WHERE ""Id"" = ANY({operations}) FOR UPDATE"),
            () => client.PatchAsync($"{Paths.OperationsPath}/{first}", new JsonObject { ["dataPointId"] = secondDataPoint }.Serialize()),
            () => client.PatchAsync($"{Paths.OperationsPath}/{second}", new JsonObject { ["dataPointId"] = firstDataPoint }.Serialize()));

        // Assert
        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NoContent, response.StatusCode));
        Assert.Equal(secondDataPoint, await GetDataPointId(first));
        Assert.Equal(firstDataPoint, await GetDataPointId(second));
    }

    [Fact]
    public async Task DeletedDeviceDoesNotRemoveTheDataPointThatAnotherDeviceTakes()
    {
        // Arrange
        var client = await AuthorizedUser();
        var (broker, device, otherOperation) = await TestInitialize();
        var dataPointId = await PrepareSubscribtion(broker);
        await AddLeftoverDataPoint(device, dataPointId);

        // Act
        var responses = await SendDuring(
            context => Take(context, dataPointId, otherOperation),
            () => client.DeleteAsync($"{Paths.DevicesPath}/{device}"));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, Assert.Single(responses).StatusCode);
        Assert.Equal(dataPointId, await GetDataPointId(otherOperation));
    }

    [Fact]
    public async Task DatabaseRejectsADataPointOfAnotherDevice()
    {
        // Arrange
        await AuthorizedUser();
        var (_, device, otherOperation) = await TestInitialize();
        var operation = await PostBooleanOperation(device);
        var dataPointId = await GetDataPointId(otherOperation);
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();

        // Act
        var exception = await Assert.ThrowsAsync<PostgresException>(() => context.Operations
            .Where(x => x.Id == operation)
            .ExecuteUpdateAsync(x => x.SetProperty(o => o.DataPointId, dataPointId)));

        // Assert
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, exception.SqlState);
    }

    private async Task<(Guid Broker, Guid Device, Guid OtherOperation)> TestInitialize()
    {
        var broker = await PostBroker();
        var home = await PostHome();
        await PutBrokerForHome(broker, home);
        var device = await PostDevice(home);
        var otherOperation = await PostBooleanOperation(await PostDevice(home));
        return (broker, device, otherOperation);
    }

    private static async Task Take(DevicesContext context, Guid dataPointId, Guid operationId)
    {
        await context.Database.ExecuteSqlAsync(
            $@"SELECT 1 FROM ""Devices"".""DataPoints"" WHERE ""Id"" = {dataPointId} FOR NO KEY UPDATE");

        var operation = await context.Operations.SingleAsync(x => x.Id == operationId);
        var dataPoint = await context.DataPoints.SingleOrDefaultAsync(x => x.Id == dataPointId);

        if (dataPoint is null)
        {
            dataPoint = new DataPoint { Id = dataPointId };
            context.DataPoints.Add(dataPoint);
        }

        dataPoint.DeviceId = operation.DeviceId;
        operation.DataPointId = dataPointId;
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Runs <paramref name="hold"/> in an open transaction, sends the requests, and commits only after all of
    /// them wait for that transaction, directly or behind each other.
    /// </summary>
    private async Task<HttpResponseMessage[]> SendDuring(
        Func<DevicesContext, Task> hold,
        params Func<Task<HttpResponseMessage>>[] requests)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<DevicesContext>();
        await using var transaction = await context.Database.BeginTransactionAsync();
        await hold(context);

        var responses = requests.Select(send => send()).ToArray();

        // pg_stat_activity does not show a connection that opens after its first read in this transaction.
        await Wait.Until(
            async token => (await context.Database
                .SqlQuery<int>($@"
                    WITH RECURSIVE waiting(pid) AS (
                        SELECT pg_backend_pid()
                        UNION
                        SELECT a.pid FROM (SELECT DISTINCT pid FROM pg_locks WHERE NOT granted) a JOIN waiting w ON w.pid = ANY(pg_blocking_pids(a.pid)))
                    SELECT count(*)::int - 1 AS ""Value"" FROM waiting")
                .ToListAsync(token))[0] == requests.Length,
            "the requests to wait for the open transaction");

        await transaction.CommitAsync();
        return await Task.WhenAll(responses);
    }

    private async Task<Guid?> GetDataPointId(Guid operationId)
    {
        using var scope = Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<DevicesContext>().Operations
            .Where(x => x.Id == operationId)
            .Select(x => x.DataPointId)
            .SingleAsync();
    }

    private async Task AssertTakenByOtherDevice(HttpResponseMessage response, Guid dataPointId, Guid otherOperationId)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("DataSourceReferenceAlreadyInUse", await response.Content.ReadAsStringAsync());

        using var scope = Services.CreateScope();
        var dataPoint = await scope.ServiceProvider.GetRequiredService<DevicesContext>().DataPoints
            .Include(x => x.Operations)
            .SingleAsync(x => x.Id == dataPointId);
        var otherOperation = Assert.Single(dataPoint.Operations);
        Assert.Equal(otherOperationId, otherOperation.Id);
        Assert.Equal(otherOperation.DeviceId, dataPoint.DeviceId);
    }
}
