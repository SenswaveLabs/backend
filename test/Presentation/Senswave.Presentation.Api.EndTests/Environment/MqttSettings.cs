namespace Senswave.Presentation.Api.EndTests.Environment;

/// <summary>
/// The MQTT broker that the tests use. The worker and the tests reach the same broker by different
/// addresses: the worker from inside the environment, the tests from outside. A broker in the API
/// points to <see cref="HostForWorker"/>; the tests connect as a device to <see cref="HostForTests"/>.
/// Every topic of a test starts with <see cref="TopicPrefix"/>.
/// <para>
/// The API allows one broker for each address in the whole instance. The broker of the upgrade data
/// set stays while the other tests run, so it points to <see cref="UpgradeHostForWorker"/>, a second
/// name of the same broker, with <see cref="PortForWorker"/>. Only the upgrade tests need it.
/// </para>
/// </summary>
public sealed record MqttSettings(
    string HostForWorker,
    int PortForWorker,
    string HostForTests,
    int PortForTests,
    string Username,
    string Password,
    string TopicPrefix,
    string? UpgradeHostForWorker);
