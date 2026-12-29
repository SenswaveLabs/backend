using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Trace;
using Senswave.Infrastructure.Diagnostics.Logging;
using Senswave.Infrastructure.Messaging.Tracking;
using Senswave.TestInfrastructure.Helpers;
using Serilog;
using Serilog.Events;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;

namespace Senswave.EndTests.Presentation.Logging;

[Trait("Collection", "UnitTests")]
public sealed class RequestTrackingTests
{
    private const string RequestId = "request-1";
    private const string UserId = "jack";
    private const string Password = "SuperSecret-1!";
    private const string ConsumedRow = "Message consumed.";
    private const string FailedRow = "Message failed.";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Consumers_HaveTheIdsOfTheCaller(bool withTelemetry)
    {
        // Arrange
        var sink = new CollectingSink();
        var spans = new SpanCollector();
        using var host = await StartHost(sink, withTelemetry ? spans : null);
        using var caller = new Activity("caller").Start();
        caller.SetBaggage(RequestTracking.BaggageName, RequestId);
        caller.SetCurrentUser(UserId);

        // Act
        using (var scope = host.Services.CreateScope())
        {
            var client = scope.ServiceProvider.GetRequiredService<IRequestClient<Ask>>();
            await client.GetResponse<Answer>(new Ask(Password));
        }

        await Wait.Until(() => Rows(sink, ConsumedRow).Count >= 2, "both messages are consumed");
        await host.StopAsync();

        // Assert
        var rows = OwnRows(sink);
        Assert.Single(rows, x => x.MessageTemplate.Text == "Request consumer ran.");
        Assert.Single(rows, x => x.MessageTemplate.Text.EndsWith("Event consumer ran.", StringComparison.Ordinal));
        Assert.All(rows, x => Assert.Equal(caller.TraceId, x.TraceId));
        Assert.All(rows, x => Assert.Equal(RequestId, Value(x, RequestTracking.BaggageName)));
        Assert.All(rows, x => Assert.Equal(UserId, Value(x, RequestTracking.UserPropertyName)));
        Assert.DoesNotContain(spans.Spans, x => x.TraceId == caller.TraceId);
    }

    [Fact]
    public async Task ExportedTrace_HasNoSpanWithAMissingParent()
    {
        // Arrange
        var sink = new CollectingSink();
        var spans = new SpanCollector();
        using var host = await StartHost(sink, spans, sampleRatio: 1);

        // Act
        await host.Services.GetRequiredService<IBus>().Publish(new Asked(Password));
        await Wait.Until(() => Rows(sink, ConsumedRow).Count >= 1, "the message is consumed");
        await host.StopAsync();

        // Assert
        var exported = spans.Spans;
        Assert.NotEmpty(exported);
        Assert.All(
            exported.Where(x => x.ParentSpanId != default),
            span => Assert.Contains(exported, x => x.SpanId == span.ParentSpanId));
    }

    [Fact]
    public async Task ConsumedMessage_LeavesOneRowOfItsConsumer()
    {
        // Arrange
        var sink = new CollectingSink();
        using var host = await StartHost(sink);

        // Act
        using (var scope = host.Services.CreateScope())
        {
            var client = scope.ServiceProvider.GetRequiredService<IRequestClient<Ask>>();
            await client.GetResponse<Answer>(new Ask(Password));
        }

        await Wait.Until(() => Rows(sink, ConsumedRow).Count >= 2, "both messages are consumed");
        await host.StopAsync();

        // Assert
        var rows = Rows(sink, ConsumedRow);
        Assert.Equal(2, rows.Count);
        Assert.All(rows, x => Assert.Equal(LogEventLevel.Information, x.Level));
        Assert.All(rows, x => Assert.True(x.Properties.ContainsKey("ElapsedMilliseconds")));

        var request = Assert.Single(rows, x => Equals(Value(x, "MessageType"), nameof(Ask)));
        Assert.EndsWith(nameof(AskConsumer), (string)Value(request, "SourceContext")!, StringComparison.Ordinal);

        var published = Assert.Single(rows, x => Equals(Value(x, "MessageType"), nameof(Asked)));
        Assert.EndsWith(nameof(AskedConsumer), (string)Value(published, "SourceContext")!, StringComparison.Ordinal);

        AssertNoRowContainsThePassword(sink);
    }

    [Fact]
    public async Task FailedMessage_LeavesAnErrorRow()
    {
        // Arrange
        var sink = new CollectingSink();
        using var host = await StartHost(sink);

        // Act
        await host.Services.GetRequiredService<IBus>().Publish(new Broken(Password));
        await Wait.Until(() => Rows(sink, FailedRow).Count >= 1, "the message has failed");
        await host.StopAsync();

        // Assert
        var row = Assert.Single(Rows(sink, FailedRow));
        Assert.Equal(LogEventLevel.Error, row.Level);
        Assert.IsType<InvalidOperationException>(row.Exception);
        Assert.Equal(nameof(Broken), Value(row, "MessageType"));
        Assert.Empty(Rows(sink, ConsumedRow));
        AssertNoRowContainsThePassword(sink);
    }

    [Fact]
    public async Task MissingRequestId_IsNotSentAsAnEmptyValue()
    {
        // Arrange
        var sink = new CollectingSink();
        using var host = await StartHost(sink);
        using var caller = new Activity("caller").Start();

        // Act
        await host.Services.GetRequiredService<IBus>().Publish(new Asked(Password));
        await Wait.Until(() => Rows(sink, ConsumedRow).Count >= 1, "the message is consumed");
        await host.StopAsync();

        // Assert
        var row = Assert.Single(OwnRows(sink), x => x.MessageTemplate.Text.EndsWith("Event consumer ran.", StringComparison.Ordinal));
        Assert.Equal(caller.TraceId, row.TraceId);
        Assert.False(row.Properties.ContainsKey(RequestTracking.BaggageName));
        Assert.Equal(false, Value(row, "HasHeader"));
        Assert.Equal(false, Value(row, "HasBaggage"));
    }

    private static async Task<IHost> StartHost(CollectingSink sink, SpanCollector? spans = null, double sampleRatio = 0)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });

        builder.Services.AddSerilog(new LoggerConfiguration()
            .MinimumLevel.Verbose()
            .Enrich.FromLogContext()
            .Enrich.WithSenswave()
            .WriteTo.Sink(sink)
            .CreateLogger(), dispose: true);

        if (spans is not null)
        {
            builder.Services.AddOpenTelemetry().WithTracing(tracing => tracing
                .SetSampler(new ParentBasedSampler(new TraceIdRatioBasedSampler(sampleRatio)))
                .AddSource("MassTransit")
                .AddProcessor(new SimpleActivityExportProcessor(spans)));
        }

        builder.Services.AddMassTransit(bus =>
        {
            bus.AddConsumer<AskConsumer>();
            bus.AddConsumer<AskedConsumer>();
            bus.AddConsumer<BrokenConsumer>();
            bus.UsingInMemory((context, config) =>
            {
                config.UseRequestTracking(context);
                config.ConfigureEndpoints(context);
            });
        });

        var host = builder.Build();
        await host.StartAsync();

        return host;
    }

    private static List<LogEvent> OwnRows(CollectingSink sink) =>
        [.. sink.Events.Where(x => Value(x, "SourceContext") is string source && source.StartsWith("Senswave.", StringComparison.Ordinal))];

    private static List<LogEvent> Rows(CollectingSink sink, string ending) =>
        [.. OwnRows(sink).Where(x => x.MessageTemplate.Text.EndsWith(ending, StringComparison.Ordinal))];

    private static object? Value(LogEvent logEvent, string name) =>
        logEvent.Properties.TryGetValue(name, out var value) ? (value as ScalarValue)?.Value : null;

    private static void AssertNoRowContainsThePassword(CollectingSink sink) =>
        Assert.All(sink.Events, x => Assert.DoesNotContain(
            Password,
            $"{x.RenderMessage(CultureInfo.InvariantCulture)} {string.Join(' ', x.Properties.Values)} {x.Exception}",
            StringComparison.Ordinal));

    private sealed record Ask(string Password);

    private sealed record Answer;

    private sealed record Asked(string Password);

    private sealed record Broken(string Password);

    private sealed class AskConsumer(ILogger<AskConsumer> logger) : IConsumer<Ask>
    {
        public async Task Consume(ConsumeContext<Ask> context)
        {
            logger.LogInformation("Request consumer ran.");
            await context.Publish(new Asked(context.Message.Password));
            await context.RespondAsync(new Answer());
        }
    }

    private sealed class AskedConsumer(ILogger<AskedConsumer> logger) : IConsumer<Asked>
    {
        public Task Consume(ConsumeContext<Asked> context)
        {
            logger.LogInformation("[HasHeader: {HasHeader}] [HasBaggage: {HasBaggage}] Event consumer ran.",
                context.Headers.TryGetHeader(RequestTracking.HeaderName, out _),
                Activity.Current?.Baggage.Any(x => x.Key == RequestTracking.BaggageName) ?? false);

            return Task.CompletedTask;
        }
    }

    private sealed class BrokenConsumer : IConsumer<Broken>
    {
        public Task Consume(ConsumeContext<Broken> context) => throw new InvalidOperationException("Broken on purpose.");
    }

    private sealed class SpanCollector : BaseExporter<Activity>
    {
        private readonly ConcurrentQueue<Activity> _spans = new();

        public IReadOnlyList<Activity> Spans => [.. _spans];

        public override ExportResult Export(in OpenTelemetry.Batch<Activity> batch)
        {
            foreach (var span in batch)
                _spans.Enqueue(span);

            return ExportResult.Success;
        }
    }
}
