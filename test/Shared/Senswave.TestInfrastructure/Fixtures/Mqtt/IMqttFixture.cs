namespace Senswave.TestInfrastructure.Fixtures.Mqtt;

public interface IMqttFixture
{
    string Hostname { get; }
    int Port { get; }
    bool UseTls { get; }

    string MqttPassword { get; }
    string MqttUsername { get; }
    string MqttVersion { get; }
}