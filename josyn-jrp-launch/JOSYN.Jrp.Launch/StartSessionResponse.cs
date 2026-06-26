namespace JOSYN.Jrp.Launch;

/// <summary>
/// Acknowledgement that a <see cref="StartSessionRequest"/> was accepted and the session launch
/// was initiated.
/// </summary>
/// <remarks>
/// The response is a fire-and-forget acknowledgement: the Gateway has validated the request and
/// handed it to <c>SessionLauncher</c>, which spawns <c>SessionBroker.exe</c> asynchronously.
/// The session GUID is allocated by <c>SessionBroker</c> after it starts — it is not known to
/// the Gateway at the time this response is returned. Callers who need the resulting session can
/// query <c>GetRecentSessions</c> after a brief delay.
/// </remarks>
public sealed record StartSessionResponse;
