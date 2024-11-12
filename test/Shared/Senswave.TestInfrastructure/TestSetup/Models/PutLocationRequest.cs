namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PutLocationRequest
{
    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
    
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }
}