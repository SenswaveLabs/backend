namespace Senswave.DataSources.EndTests.ConnectionTests.StartConnection;

public class StartConnectionRequest
{
    [JsonPropertyName("password")]
    public string Password { get; set; }

    [JsonPropertyName("username")]
    public string Username { get; set; }
}
