namespace Senswave.TestInfrastructure.Helpers;

/// <summary>
/// Process-wide settings that every test host needs.
/// </summary>
internal static class TestHostDefaults
{
    /// <summary>
    /// Turns off the telemetry export, because it keeps finished hosts in memory.
    /// Turns off reloading configuration when appsettings files change.
    /// Each host would otherwise hold inotify watchers on its appsettings files. One end-test process
    /// starts a host per test class, so on Linux it reaches the per-user inotify limit (128 by default)
    /// and the remaining hosts fail to start. Tests never change configuration files while running.
    /// </summary>
    public static void Apply()
    {
        Environment.SetEnvironmentVariable("DOTNET_hostBuilder__reloadConfigOnChange", "false");
        Environment.SetEnvironmentVariable("Diagnostics__OpenTelemetry__Enabled", "false");
    }
}
