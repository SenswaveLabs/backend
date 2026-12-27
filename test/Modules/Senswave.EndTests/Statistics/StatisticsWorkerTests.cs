// The alias keeps the Program class of the worker apart from the one of the API.
extern alias StatisticsWorkerProgram;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Senswave.Infrastructure.Diagnostics.OpenTelemetry;
using Senswave.TestInfrastructure.Metrics;
using Senswave.TestInfrastructure.TestEnvironments.Base;
using StatisticsWorkerProgram::Senswave.Presentation.Statistics.Worker.Statistics;

namespace Senswave.EndTests.Statistics;

[Trait("Collection", "EndTest")]
public class StatisticsWorkerTests(BaseTestEnvironment factory) : BaseFeatureTest(factory)
{
    [Fact]
    public async Task RecordsTheCountsOfEveryModule()
    {
        // Arrange
        var (client, _, _) = await CreateClientWithConsent();
        await client.GetAsync(Paths.UsersPath);
        await PostBroker();

        using var meterFactory = new TestMeterFactory();
        using var registered = new MetricRecorder<long>(meterFactory, "senswave.users.registered");
        using var active = new MetricRecorder<long>(meterFactory, "senswave.users.active");
        using var devices = new MetricRecorder<long>(meterFactory, "senswave.inventory.devices");
        using var homes = new MetricRecorder<long>(meterFactory, "senswave.inventory.homes");
        using var automations = new MetricRecorder<long>(meterFactory, "senswave.inventory.automations");
        using var brokers = new MetricRecorder<long>(meterFactory, "senswave.inventory.brokers");
        using var worker = CreateWorker(meterFactory, new OpenTelemetryOptions { Enabled = true });

        // Act
        await worker.StartAsync(CancellationToken.None);
        await WaitUntil(() => brokers.Measurements.Count == 1);
        await worker.StopAsync(CancellationToken.None);

        // Assert: other tests use the same database, so exact counts are not known.
        Assert.True(Assert.Single(registered.Measurements).Value >= 1);
        Assert.Equal(["1d", "7d", "30d"], active.Measurements.Select(x => x.Tag("activity.window")));
        Assert.All(active.Measurements, x => Assert.True(x.Value >= 1));
        Assert.Single(devices.Measurements);
        Assert.Single(homes.Measurements);
        Assert.Equal([true, false], automations.Measurements.Select(x => x.Tag("automation.enabled")));
        Assert.True(Assert.Single(brokers.Measurements).Value >= 1);
    }

    [Fact]
    public async Task SkipsModulesWhoseMeterIsOff()
    {
        // Arrange
        using var meterFactory = new TestMeterFactory();
        using var registered = new MetricRecorder<long>(meterFactory, "senswave.users.registered");
        using var automations = new MetricRecorder<long>(meterFactory, "senswave.inventory.automations");
        using var worker = CreateWorker(meterFactory, new OpenTelemetryOptions { Enabled = true, Metrics = new() { Users = false } });

        // Act
        await worker.StartAsync(CancellationToken.None);
        await WaitUntil(() => automations.Measurements.Count == 2);
        await worker.StopAsync(CancellationToken.None);

        // Assert
        Assert.Empty(registered.Measurements);
    }

    private StatisticsWorker CreateWorker(TestMeterFactory meterFactory, OpenTelemetryOptions options) => new(
        Factory.Services.GetRequiredService<IServiceScopeFactory>(),
        Options.Create(options),
        new StatisticsMetrics(meterFactory),
        TimeProvider.System,
        NullLogger<StatisticsWorker>.Instance);

    private static async Task WaitUntil(Func<bool> condition)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));

        while (!condition())
            await Task.Delay(50, timeout.Token);
    }
}
