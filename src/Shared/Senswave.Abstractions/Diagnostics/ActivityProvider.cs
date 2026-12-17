using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Senswave.Abstractions.Diagnostics;

[SuppressMessage("Reliability", "CA1001", Justification = "Providers are singletons, so the source lives as long as the application.")]
public abstract class ActivityProvider(string name) : IActivityProvider
{
    protected readonly ActivitySource activitySource = new(name);

    public virtual Activity? StartActivity(string name, ActivityKind activityKind = ActivityKind.Internal) => activitySource.StartActivity(name, activityKind)!;
}
