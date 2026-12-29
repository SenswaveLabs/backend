using Microsoft.Extensions.Configuration;
using Senswave.Infrastructure.Diagnostics.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Display;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;

namespace Senswave.EndTests.Presentation.Logging;

[Trait("Collection", "UnitTests")]
public sealed class LogRowTests
{
    private const string ApiSettings = "Senswave.Presentation.Api/appsettings.json";
    private const string HomesClass = "Senswave.Homes.Application.HomeSharing";

    [Fact]
    public void ApiLogger_AddsModuleAndRequestId()
    {
        // Arrange
        var sink = new CollectingSink();
        using var logger = CreateApiLogger(sink);
        using var activity = new Activity("test").Start();
        activity.SetBaggage(RequestTracking.BaggageName, "request-1");

        // Act
        logger.ForContext(Constants.SourceContextPropertyName, HomesClass).Warning("Text.");
        logger.ForContext(Constants.SourceContextPropertyName, "Microsoft.X").Warning("Text.");

        // Assert
        var events = sink.Events;
        Assert.Equal(2, events.Count);
        Assert.Equal("Homes", Value(events[0], "Module"));
        Assert.False(events[1].Properties.ContainsKey("Module"));
        Assert.All(events, x => Assert.Equal("request-1", Value(x, RequestTracking.BaggageName)));
        Assert.All(events, x => Assert.Equal(Environment.MachineName, Value(x, "MachineName")));
    }

    [Fact]
    public void ApiOutputTemplate_RendersRow()
    {
        // Arrange
        var sink = new CollectingSink();
        using var logger = CreateApiLogger(sink);
        var formatter = new MessageTemplateTextFormatter(OutputTemplate(ApiSettings)!, CultureInfo.InvariantCulture);
        using var activity = new Activity("test").Start();
        activity.SetBaggage(RequestTracking.BaggageName, "x");
        activity.SetCurrentUser("jack");
        using var row = new StringWriter();

        // Act
        logger.ForContext(Constants.SourceContextPropertyName, HomesClass).Information("Text.");
        formatter.Format(Assert.Single(sink.Events), row);

        // Assert
        Assert.EndsWith(
            $" INF] [ReqId: x] [TraceId: {activity.TraceId}] [User: jack] [Module: Homes] Text.{Environment.NewLine}",
            row.ToString(),
            StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Senswave.Presentation.Api/appsettings.Test.json")]
    [InlineData("Senswave.Presentation.DataSource.Worker/appsettings.json")]
    [InlineData("Senswave.Presentation.Seed/appsettings.json")]
    [InlineData("Senswave.Presentation.Statistics.Worker/appsettings.json")]
    public void Settings_UseTheSameRowFormat(string file)
    {
        // Arrange
        var expected = OutputTemplate(ApiSettings);

        // Act
        var settings = Load(file);

        // Assert
        Assert.NotNull(expected);
        Assert.Equal(expected, OutputTemplate(file));
        Assert.Contains("Senswave.Infrastructure", Values(settings, "Serilog:Using"));
        Assert.Contains("WithSenswave", Values(settings, "Serilog:Enrich"));
    }

    // An override is a plain text, so a renamed consumer would silently become noisy again.
    [Theory]
    [InlineData(ApiSettings)]
    [InlineData("Senswave.Presentation.DataSource.Worker/appsettings.json")]
    public void QuietClasses_Exist(string file)
    {
        // Arrange
        var assemblies = Directory.GetFiles(AppContext.BaseDirectory, "Senswave.*.dll")
            .Select(x => Assembly.Load(Path.GetFileNameWithoutExtension(x)))
            .ToList();

        // Act
        var names = Load(file).GetSection("Serilog:MinimumLevel:Override").GetChildren()
            .Select(x => x.Key)
            .Where(x => x.StartsWith("Senswave.", StringComparison.Ordinal))
            .ToList();

        // Assert
        Assert.NotEmpty(names);
        Assert.All(names, name => Assert.Contains(assemblies, x => x.GetType(name) is not null));
    }

    private static Logger CreateApiLogger(CollectingSink sink)
    {
        // The sinks of the file are left out, so that the test writes no log file.
        var settings = new ConfigurationBuilder()
            .AddInMemoryCollection(Load(ApiSettings).AsEnumerable()
                .Where(x => !x.Key.StartsWith("Serilog:WriteTo", StringComparison.Ordinal)))
            .Build();

        return new LoggerConfiguration()
            .ReadFrom.Configuration(settings)
            .WriteTo.Sink(sink)
            .CreateLogger();
    }

    private static IConfigurationRoot Load(string file)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (!File.Exists(Path.Combine(directory!.FullName, "Senswave.slnx")))
            directory = directory.Parent;

        return new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(directory.FullName, "src", "Presentation", file))
            .Build();
    }

    private static string? OutputTemplate(string file) => Load(file)["Serilog:WriteTo:0:Args:outputTemplate"];

    private static IEnumerable<string?> Values(IConfiguration settings, string section) =>
        settings.GetSection(section).GetChildren().Select(x => x.Value);

    private static object? Value(LogEvent logEvent, string name) => ((ScalarValue)logEvent.Properties[name]).Value;
}
