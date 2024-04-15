namespace Senswave.DataSources.EndTests.BrokerTests.PutCredentials;

internal class PutCredentialsRequest
{
    [JsonPropertyName("username")]
    public string Username { get; set; }
    [JsonPropertyName("password")]
    public string Password { get; set; }
}
