using Serilog.Core;
using Serilog.Events;
using System.Collections.Concurrent;

namespace Senswave.EndTests.Presentation.Logging;

public sealed class CollectingSink : ILogEventSink
{
    private readonly ConcurrentQueue<LogEvent> _events = new();

    public IReadOnlyList<LogEvent> Events => [.. _events];

    public void Emit(LogEvent logEvent) => _events.Enqueue(logEvent);
}
