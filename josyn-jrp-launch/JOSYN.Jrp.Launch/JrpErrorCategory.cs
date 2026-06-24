namespace JOSYN.Jrp.Launch;

/// <summary>
/// The named categories of failure the JRP seam can report.
/// </summary>
/// <remarks>
/// Defined in <c>JOSYN.Jrp.Launch</c> so both the launch contract and the surface contract
/// (<c>JOSYN.Jrp.Surface</c>) share a single, stable error vocabulary. Each category has an
/// obvious HTTP mapping when the Gateway serves JRP over HTTPS (e.g. <see cref="NotFound"/> →
/// 404, <see cref="Unauthorized"/> → 401/403, <see cref="Unavailable"/> → 503,
/// <see cref="Timeout"/> → 504). Defined from the first version so the taxonomy is complete
/// before the network boundary is real (ADR-031 DS-2).
/// </remarks>
public enum JrpErrorCategory
{
    /// <summary>The requested resource does not exist.</summary>
    NotFound,

    /// <summary>The request itself was malformed or violated a precondition.</summary>
    Invalid,

    /// <summary>The caller is not authorised. Reserved for when auth is enforced (ADR-030 D-9).</summary>
    Unauthorized,

    /// <summary>The target machine/Gateway could not be reached. Transport-only.</summary>
    Unavailable,

    /// <summary>The request exceeded its time budget or was cancelled. Transport-only.</summary>
    Timeout,

    /// <summary>An unexpected internal failure occurred while serving the request.</summary>
    Internal
}
