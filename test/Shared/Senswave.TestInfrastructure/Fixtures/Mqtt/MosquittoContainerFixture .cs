using System.Reflection;
using System.Text;

namespace Senswave.TestInfrastructure.Fixtures.Mqtt;

public class MosquittoContainerFixture : IMqttFixture //,IAsyncLifetime
{
    //private readonly IContainer _container;

    public string Hostname => "localhost";

    public int Port => 1883;

    public bool UseTls => false;

    public string MqttUsername => "admin";
    public string MqttPassword => "admin";

    public string MqttVersion => "MqttV5";

    public MosquittoContainerFixture()
    {
        //var configFolderPath = PrepareConfiguration();

        //var builder = new ContainerBuilder()
        //    .WithImage("eclipse-mosquitto")
        //    .WithPortBinding(1883, true)
        //    .WithVolumeMount("/mosquitto", "/mosquitto/config")
        //    .WithWaitStrategy(Wait.ForUnixContainer().UntilPortIsAvailable(1883));

        //_container = builder.Build();
    }

    //public async Task InitializeAsync()
    //{
    //    //await _container.StartAsync();
    //    //await CreateUser();
    //}

    //public async Task DisposeAsync()
    //{
    //    await _container.StopAsync();
    //    await _container.DisposeAsync();
    //}

    #region Privates

    private string PrepareConfiguration()
    {
        var basePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        var configFolder = Path.Combine(basePath, "mosquitto");

        Directory.CreateDirectory(configFolder);

        using var file = File.Create(Path.Combine(configFolder, "mosquitto.conf"));
        file.Write(Encoding.UTF8.GetBytes(MosquittoConfiguration()));

        using var passwordFile = File.Create(Path.Combine(configFolder, "pwfile"));

        return configFolder;
    }

    private string MosquittoConfiguration()
        => @"allow_anonymous true
listener 1883
protocol mqtt
listener 9001
protocol websockets
persistence true
password_file /mosquitto/config/pwfile
persistence_file mosquitto.db
persistence_location /mosquitto/data/";

    //private async Task CreateUser()
    //{
    //    // Arrange
    //    var canncelationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(120));
    //    var command = $"mosquitto_passwd -b -c /mosquitto/config/pwfile {MqttUsername} {MqttPassword}";
    //    var processInfo = new ProcessStartInfo("docker", $"exec -it {_container.Id} {command}")
    //    {
    //        CreateNoWindow = true,
    //        UseShellExecute = false,
    //        RedirectStandardOutput = true,
    //        RedirectStandardError = true
    //    };

    //    //Act
    //    using var process = new Process();
    //    process.StartInfo = processInfo;
    //    process.Start();
    //    process.BeginOutputReadLine();
    //    process.BeginErrorReadLine();
    //    await process.WaitForExitAsync(canncelationTokenSource.Token);
      
    //    if (!process.HasExited)
    //        process.Kill();
        
    //    //Assert
    //    Assert.Equal(0, process.ExitCode);

    //    //Cleanup
    //    process.Close();
    //}

    #endregion
}