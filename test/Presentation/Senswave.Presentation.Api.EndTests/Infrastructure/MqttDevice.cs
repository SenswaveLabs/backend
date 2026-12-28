using System.Collections.Concurrent;
using System.Threading.Channels;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Formatter;
using MQTTnet.Protocol;

namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// The tests as an MQTT device: a client of the broker of <see cref="MqttSettings"/>, reached at
/// the address for the tests. It publishes, subscribes and waits for messages. Topics come from
/// <c>EnvironmentTest.NewTopic</c>, so runs on a shared broker do not see each other.
/// </summary>
public sealed class MqttDevice : IAsyncDisposable
{
    private readonly IMqttClient _client;

    // Each subscribed filter keeps the payloads that arrived on it, so a message that arrives
    // before WaitForMessage is called is not lost.
    private readonly ConcurrentDictionary<string, Channel<string>> _received = new(StringComparer.Ordinal);

    private MqttDevice(IMqttClient client)
    {
        _client = client;
        _client.ApplicationMessageReceivedAsync += OnMessage;
    }

    /// <summary>
    /// Connects a device. A <paramref name="clientId"/> that another client already uses makes the
    /// broker take the session over and disconnect that client; by default the id is new.
    /// </summary>
    public static async Task<MqttDevice> Connect(MqttSettings settings, string? clientId = null)
    {
        var client = new MqttFactory().CreateMqttClient();
        var device = new MqttDevice(client);

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(settings.HostForTests, settings.PortForTests)
            .WithCredentials(settings.Username, settings.Password)
            .WithTlsOptions(tls => tls.UseTls(settings.UseTls))
            .WithClientId(clientId ?? $"e2e-device-{Guid.NewGuid():N}")
            .WithProtocolVersion(MqttProtocolVersion.V500)
            .WithCleanSession()
            .Build();

        try
        {
            var result = await client.ConnectAsync(options);
            if (result.ResultCode != MqttClientConnectResultCode.Success)
            {
                throw new InvalidOperationException(
                    $"The device could not connect to {settings.HostForTests}:{settings.PortForTests}: {result.ResultCode} {result.ReasonString}");
            }

            return device;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    public async Task Publish(string topic, string payload)
    {
        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload(payload)
            .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        var result = await _client.PublishAsync(message);
        if (!result.IsSuccess)
            throw new InvalidOperationException($"The device could not publish to '{topic}': {result.ReasonCode} {result.ReasonString}");
    }

    /// <summary>
    /// Subscribes to <paramref name="topic"/>, which may hold wildcards. Messages count from now on.
    /// </summary>
    public async Task Subscribe(string topic)
    {
        _received.TryAdd(topic, Channel.CreateUnbounded<string>());

        var options = new MqttClientSubscribeOptionsBuilder()
            .WithTopicFilter(topic, MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        var result = await _client.SubscribeAsync(options);
        var code = result.Items.Single().ResultCode;
        if (code > MqttClientSubscribeResultCode.GrantedQoS2)
            throw new InvalidOperationException($"The device could not subscribe to '{topic}': {code}");
    }

    /// <summary>
    /// The payload of the next message on <paramref name="topic"/>, the same filter that was given
    /// to <see cref="Subscribe"/>. Each message is returned once.
    /// </summary>
    public async Task<string> WaitForMessage(string topic, TimeSpan timeout)
    {
        if (!_received.TryGetValue(topic, out var messages))
            throw new InvalidOperationException($"The device has not subscribed to '{topic}'.");

        using var deadline = new CancellationTokenSource(timeout);
        try
        {
            return await messages.Reader.ReadAsync(deadline.Token);
        }
        catch (OperationCanceledException) when (deadline.IsCancellationRequested)
        {
            throw new TimeoutException($"Timed out after {timeout.TotalSeconds:0} s waiting for a message on '{topic}'.");
        }
    }

    public async ValueTask DisposeAsync()
    {
        _client.ApplicationMessageReceivedAsync -= OnMessage;

        try
        {
            if (_client.IsConnected)
                await _client.DisconnectAsync();
        }
        finally
        {
            _client.Dispose();
        }
    }

    private Task OnMessage(MqttApplicationMessageReceivedEventArgs args)
    {
        var topic = args.ApplicationMessage.Topic;
        var payload = args.ApplicationMessage.ConvertPayloadToString() ?? string.Empty;

        foreach (var (filter, messages) in _received)
        {
            if (MqttTopicFilterComparer.Compare(topic, filter) == MqttTopicFilterCompareResult.IsMatch)
                messages.Writer.TryWrite(payload);
        }

        return Task.CompletedTask;
    }
}
