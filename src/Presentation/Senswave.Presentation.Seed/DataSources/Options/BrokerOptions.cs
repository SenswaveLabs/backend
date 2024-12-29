namespace Senswave.Presentation.Seed.DataSources.Options;

public class BrokerOptions
{
    public bool Create { get; set; } = false;

    public string Name { get; set; }
    public string Url { get; set; }
    public int Port { get; set; }

    public string Username { get; set; }
    public string Password { get; set; }
}
