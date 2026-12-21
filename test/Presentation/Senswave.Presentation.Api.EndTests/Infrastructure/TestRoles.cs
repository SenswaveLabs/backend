namespace Senswave.Presentation.Api.EndTests.Infrastructure;

/// <summary>
/// The accounts that play the three roles of a test: the owner creates the resources, the guest
/// gets access through a sharing, and the intruder has no access.
/// </summary>
public sealed record TestRoles(ApiSession Owner, ApiSession Guest, ApiSession Intruder);
