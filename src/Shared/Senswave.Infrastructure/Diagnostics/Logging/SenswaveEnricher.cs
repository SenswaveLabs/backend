using Serilog.Core;
using Serilog.Events;
using System.Diagnostics;
using System.Reflection;

namespace Senswave.Infrastructure.Diagnostics.Logging;

internal sealed class SenswaveEnricher : ILogEventEnricher
{
    private const string Root = "Senswave.";

    private static readonly string? Version = Assembly.GetEntryAssembly()?
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory factory)
    {
        logEvent.AddPropertyIfAbsent(factory.CreateProperty("Version", Version));
        logEvent.AddPropertyIfAbsent(factory.CreateProperty("MachineName", Environment.MachineName));

        if (Activity.Current?.GetBaggageItem(RequestTracking.BaggageName) is { } requestId)
            logEvent.AddPropertyIfAbsent(factory.CreateProperty(RequestTracking.BaggageName, requestId));

        if (Activity.Current?.GetCurrentUser() is { } userId)
            logEvent.AddPropertyIfAbsent(factory.CreateProperty(RequestTracking.UserPropertyName, userId));

        if (logEvent.Properties.TryGetValue("SourceContext", out var value) &&
            value is ScalarValue { Value: string source } &&
            source.StartsWith(Root, StringComparison.Ordinal))
        {
            logEvent.AddPropertyIfAbsent(factory.CreateProperty("Module", source.Split('.')[1]));
        }
    }
}
