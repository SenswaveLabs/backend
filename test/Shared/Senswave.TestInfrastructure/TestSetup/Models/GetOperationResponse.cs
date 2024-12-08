namespace Senswave.TestInfrastructure.TestSetup.Models;

public class GetOperationResponse
{
    [JsonPropertyName("value")]
    public string Value {get;set;} = string.Empty;
}