namespace JOSYN.Jrp.Launch;

/// <summary>
/// Request: launch a new session for the named job on the target machine.
/// </summary>
/// <remarks>
/// The full command envelope (actor, target, correlation) is present from the first version
/// so that audit and auth enforcement (ADR-030 D-9/D-10) can be added without a contract change.
/// <para>
/// Arguments are passed as a Base64-encoded JSON payload — the same encoding used by the JAP
/// named-pipe protocol — keeping the wire shape consistent across transport layers.
/// </para>
/// </remarks>
public sealed record StartSessionRequest
{
    /// <summary>Machine and environment the request is addressed to.</summary>
    public required JrpTarget Target { get; init; }

    /// <summary>The user or service principal issuing the request. Enforcement deferred; present from day 1.</summary>
    public required string Actor { get; init; }

    /// <summary>Correlation ID for tracing this request through logs and future audit records.</summary>
    public required Guid CorrelationId { get; init; }

    /// <summary>Registry name of the job to launch.</summary>
    public required string JobName { get; init; }

    /// <summary>Base64-encoded JSON argument payload for the job (ADR-032 Decision 3).</summary>
    public required string ArgumentsBase64 { get; init; }
}
