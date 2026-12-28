namespace Senswave.Presentation.Api.EndTests.Environment;

/// <summary>
/// The MQTT broker that the tests use. The worker and the tests reach the same broker by different
/// addresses: the worker from inside the environment, the tests from outside. A broker in the API
/// points to <see cref="HostForWorker"/>; the tests connect as a device to <see cref="HostForTests"/>.
/// Every topic of a test starts with <see cref="TopicPrefix"/>. With <see cref="UseTls"/> both connect
/// with TLS, so the certificate of the broker must be valid for all its host names.
/// <para>
/// The API allows one broker for each address in the whole instance. The broker of the upgrade data
/// set points to <see cref="UpgradeHostForWorker"/>, with <see cref="PortForWorker"/>. It is a second
/// name of the same broker when other tests run while the data set exists, as in CI. Without one it is
/// <see cref="HostForWorker"/>, and the other tests may only run after the second upgrade phase.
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
    bool UseTls,
    string UpgradeHostForWorker);
