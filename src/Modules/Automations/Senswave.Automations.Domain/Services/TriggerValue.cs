namespace Senswave.Automations.Domain.Services;

/// <summary>
/// The form in which trigger values are stored and compared: compact JSON text with default options.
/// The trigger service and the run flow must both use it, or equal values would look different.
/// </summary>
/// <remarks>
/// Comparing text is valid because equal values always give the same text. Devices turns every
/// payload into a typed value before it sends it: a number becomes a <see cref="double"/> or an
/// <see cref="int"/>, so the payloads <c>1</c>, <c>1.0</c> and <c>1.00</c> all give <c>1</c>; a
/// boolean gives only <c>true</c> or <c>false</c>, whatever the device sent; a text gives one
/// quoted string. No operation type has an object as its value, so the order of properties
/// cannot differ. If Devices ever sends raw payloads or objects, this comparison must change.
/// </remarks>
public static class TriggerValue
{
    public static string? ToComparable(JsonNode? value) => value?.ToJsonString();
}
