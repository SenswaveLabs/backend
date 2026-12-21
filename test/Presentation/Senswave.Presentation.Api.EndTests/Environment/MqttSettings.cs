namespace Senswave.Presentation.Api.EndTests.Environment;

/// <summary>
/// The MQTT broker that the tests use. The worker and the tests reach the same broker by different
/// addresses: the worker from inside the environment, the tests from outside. A broker in the API
/// points to <see cref="HostForWorker"/>; the tests connect as a device to <see cref="HostForTests"/>.
/// Every topic of a test starts with <see cref="TopicPrefix"/>.
/// </summary>
public sealed record MqttSettings(
    string HostForWorker,
    int PortForWorker,
    string HostForTests,
    int PortForTests,
    string Username,
    string Password,
    string TopicPrefix);
