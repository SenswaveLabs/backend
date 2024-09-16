namespace Senswave.TestInfrastructure.TestSetup.Models;

public class PutLocationRequest
{
    [JsonPropertyName("country")]
    public string Country { get; set; }
    
    [JsonPropertyName("city")]
    public string City { get; set; }
    
    [JsonPropertyName("street")]
    public string Street { get; set; }
    
    [JsonPropertyName("houseNumber")]
    public string HouseNumber { get; set; }
    
    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
    
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }
}