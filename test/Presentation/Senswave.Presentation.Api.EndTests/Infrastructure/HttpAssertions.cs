namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// Assertions on an answer of the API. They are members of <see cref="Assert"/>, so a test calls
/// them like every other assertion.
/// </summary>
internal static class HttpAssertions
{
    extension(Assert)
    {
        /// <summary>
        /// Checks the status of the answer. When the status is another one, the failure message
        /// holds the body, because the body says why the API refused.
        /// </summary>
        public static async Task Status(HttpStatusCode expected, HttpResponseMessage response)
        {
            if (response.StatusCode == expected)
                return;

            var body = await response.Content.ReadAsStringAsync();
            Assert.Fail($"Expected {expected} but got {(int)response.StatusCode}: {body}");
        }

        /// <summary>
        /// Checks the status of the answer and returns the body as <typeparamref name="T"/>.
        /// </summary>
        public static async Task<T> StatusAndBody<T>(HttpStatusCode expected, HttpResponseMessage response)
        {
            await Assert.Status(expected, response);

            var body = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(body, JsonSerializerOptions.Web)
                ?? throw new InvalidOperationException($"The answer is not a {typeof(T).Name}: {body}");
        }
    }
}
