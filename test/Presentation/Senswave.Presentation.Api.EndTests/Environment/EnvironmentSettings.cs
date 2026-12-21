namespace Senswave.Presentation.Api.EndTests.Environment;

/// <summary>
/// Where the environment under test is and which accounts the tests use. Environment variables
/// override the values of <c>environment.env</c>.
/// </summary>
public sealed class EnvironmentSettings
{
    public const string FileName = "environment.env";
    public const string MqttUpgradeHostForWorkerName = "SENSWAVE_MQTT_UPGRADE_HOST_FOR_WORKER";

    private const string ApiUrlName = "SENSWAVE_API_URL";
    private const string HealthUrlName = "SENSWAVE_HEALTH_URL";
    private const string MailboxUrlName = "SENSWAVE_MAILBOX_URL";
    private const string RunPrefixName = "SENSWAVE_RUN_PREFIX";
    private const string UpgradePrefixName = "SENSWAVE_UPGRADE_PREFIX";
    private const string ReadyTimeoutName = "SENSWAVE_READY_TIMEOUT_SECONDS";
    private const string MqttHostForWorkerName = "SENSWAVE_MQTT_HOST_FOR_WORKER";
    private const string MqttPortForWorkerName = "SENSWAVE_MQTT_PORT_FOR_WORKER";
    private const string MqttHostForTestsName = "SENSWAVE_MQTT_HOST_FOR_TESTS";
    private const string MqttPortForTestsName = "SENSWAVE_MQTT_PORT_FOR_TESTS";
    private const string MqttTopicPrefixName = "SENSWAVE_MQTT_TOPIC_PREFIX";
    private const string VariablePrefix = "SENSWAVE_";
    private const int MinPrefixLength = 6;

    private EnvironmentSettings(
        Uri apiUrl,
        Uri? healthUrl,
        Uri? mailboxUrl,
        TestAccount owner,
        TestAccount guest,
        TestAccount intruder,
        string runPrefix,
        string upgradePrefix,
        TimeSpan readyTimeout,
        MqttSettings mqtt)
    {
        ApiUrl = apiUrl;
        HealthUrl = healthUrl;
        MailboxUrl = mailboxUrl;
        Owner = owner;
        Guest = guest;
        Intruder = intruder;
        RunPrefix = runPrefix;
        UpgradePrefix = upgradePrefix;
        ReadyTimeout = readyTimeout;
        Mqtt = mqtt;
    }

    public Uri ApiUrl { get; }
    public Uri? HealthUrl { get; }
    public Uri? MailboxUrl { get; }
    public TestAccount Owner { get; }
    public TestAccount Guest { get; }
    public TestAccount Intruder { get; }
    public string RunPrefix { get; }
    public string UpgradePrefix { get; }
    public TimeSpan ReadyTimeout { get; }
    public MqttSettings Mqtt { get; }

    public static EnvironmentSettings Load()
    {
        var values = new Dictionary<string, string>();

        var file = Path.Combine(AppContext.BaseDirectory, FileName);
        if (File.Exists(file))
            values = EnvFile.Parse(File.ReadAllText(file));

        foreach (System.Collections.DictionaryEntry variable in System.Environment.GetEnvironmentVariables())
        {
            var name = (string)variable.Key;
            if (name.StartsWith(VariablePrefix, StringComparison.Ordinal))
                values[name] = (string?)variable.Value ?? string.Empty;
        }

        return From(values);
    }

    public static EnvironmentSettings From(IReadOnlyDictionary<string, string> values)
    {
        var missing = new List<string>();

        string Required(string name)
        {
            var value = Optional(values, name);
            if (value is null)
                missing.Add(name);

            return value ?? string.Empty;
        }

        var apiUrl = Required(ApiUrlName);
        var owner = new TestAccount(Required("SENSWAVE_OWNER_EMAIL"), Required("SENSWAVE_OWNER_PASSWORD"));
        var guest = new TestAccount(Required("SENSWAVE_GUEST_EMAIL"), Required("SENSWAVE_GUEST_PASSWORD"));
        var intruder = new TestAccount(Required("SENSWAVE_INTRUDER_EMAIL"), Required("SENSWAVE_INTRUDER_PASSWORD"));
        var mqttHostForWorker = Required(MqttHostForWorkerName);
        var mqttPortForWorker = Required(MqttPortForWorkerName);
        var mqttHostForTests = Required(MqttHostForTestsName);
        var mqttPortForTests = Required(MqttPortForTestsName);
        var mqttUsername = Required("SENSWAVE_MQTT_USERNAME");
        var mqttPassword = Required("SENSWAVE_MQTT_PASSWORD");

        if (missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"Set these variables in {FileName} or in the environment: {string.Join(", ", missing)}.");
        }

        var runPrefix = Optional(values, RunPrefixName) ?? "e2e-run-";
        var upgradePrefix = Optional(values, UpgradePrefixName) ?? "e2e-upgrade-";
        if (runPrefix.StartsWith(upgradePrefix, StringComparison.Ordinal)
            || upgradePrefix.StartsWith(runPrefix, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"{RunPrefixName} '{runPrefix}' and {UpgradePrefixName} '{upgradePrefix}' must not start with each other.");
        }

        RequireSafePrefix(RunPrefixName, runPrefix);
        RequireSafePrefix(UpgradePrefixName, upgradePrefix);

        var readyTimeout = TimeSpan.FromSeconds(180);
        var readyTimeoutText = Optional(values, ReadyTimeoutName);
        if (readyTimeoutText is not null)
        {
            if (!int.TryParse(readyTimeoutText, out var seconds) || seconds <= 0)
                throw new InvalidOperationException($"{ReadyTimeoutName} must be a positive number of seconds.");

            readyTimeout = TimeSpan.FromSeconds(seconds);
        }

        var healthUrl = Optional(values, HealthUrlName);
        var mailboxUrl = Optional(values, MailboxUrlName);

        // The API allows one broker for each address, so the upgrade broker needs another name.
        var mqttUpgradeHostForWorker = Optional(values, MqttUpgradeHostForWorkerName);
        if (string.Equals(mqttUpgradeHostForWorker, mqttHostForWorker, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"{MqttUpgradeHostForWorkerName} '{mqttUpgradeHostForWorker}' must differ from {MqttHostForWorkerName}.");
        }

        var mqtt = new MqttSettings(
            mqttHostForWorker,
            Port(MqttPortForWorkerName, mqttPortForWorker),
            mqttHostForTests,
            Port(MqttPortForTestsName, mqttPortForTests),
            mqttUsername,
            mqttPassword,
            Optional(values, MqttTopicPrefixName) ?? "e2e/",
            mqttUpgradeHostForWorker);

        return new EnvironmentSettings(
            DirectoryUrl(ApiUrlName, apiUrl),
            healthUrl is null ? null : AbsoluteUrl(HealthUrlName, healthUrl),
            mailboxUrl is null ? null : DirectoryUrl(MailboxUrlName, mailboxUrl),
            owner,
            guest,
            intruder,
            runPrefix,
            upgradePrefix,
            readyTimeout,
            mqtt);
    }

    // The sweeper deletes every resource whose name starts with a prefix, so a short prefix is dangerous.
    private static void RequireSafePrefix(string name, string prefix)
    {
        if (prefix.Length < MinPrefixLength || !prefix.EndsWith('-'))
        {
            throw new InvalidOperationException(
                $"{name} '{prefix}' must be at least {MinPrefixLength} characters long and end with '-'.");
        }
    }

    private static int Port(string name, string value) =>
        int.TryParse(value, out var port) && port is >= 1 and <= 65535
            ? port
            : throw new InvalidOperationException($"{name} '{value}' must be a port number from 1 to 65535.");

    private static string? Optional(IReadOnlyDictionary<string, string> values, string name) =>
        values.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value) ? value.Trim() : null;

    // A base address must end with '/', or relative paths such as "api/v1/homes" drop its last segment.
    private static Uri DirectoryUrl(string name, string value) =>
        AbsoluteUrl(name, value.EndsWith('/') ? value : value + "/");

    private static Uri AbsoluteUrl(string name, string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var url)
            ? url
            : throw new InvalidOperationException($"{name} '{value}' is not an absolute URL.");
}
