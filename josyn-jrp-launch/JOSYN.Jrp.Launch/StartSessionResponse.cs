namespace JOSYN.Jrp.Launch;

/// <summary>
/// Successful response to a <see cref="StartSessionRequest"/>: the allocated session GUID.
/// </summary>
/// <remarks>
/// The GUID is allocated by the platform-resident Gateway before the job process is spawned.
/// It is the primary correlation handle for the session across all platform stores and logs.
/// </remarks>
public sealed record StartSessionResponse
{
    /// <summary>The GUID allocated for the new session by the Gateway.</summary>
    public required Guid SessionGuid { get; init; }
}
