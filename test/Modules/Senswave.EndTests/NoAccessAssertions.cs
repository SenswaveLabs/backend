using System.Text.Json.Nodes;

namespace Senswave.EndTests;

internal static class NoAccessAssertions
{
    public static async Task AssertSameNotFound(HttpResponseMessage missing, HttpResponseMessage foreign, string request = "")
    {
        var missingAnswer = await ReadAnswer(missing);

        Assert.StartsWith($"{request} {HttpStatusCode.NotFound}", $"{request} {missingAnswer}");
        Assert.Equal($"{request} {missingAnswer}", $"{request} {await ReadAnswer(foreign)}");
    }

    private static async Task<string> ReadAnswer(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        var errors = body.Length == 0 ? null : JsonNode.Parse(body)!["errors"];

        return $"{response.StatusCode} {errors?.ToJsonString()}";
    }
}
