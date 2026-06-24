using JOSYN.Jap.Contract;

namespace JOSYN.Jrp.Launch;

/// <summary>
/// Identifies the machine and environment a JRP request is addressed to.
/// Every JRP request carries a target from its first version (ADR-031 DS-2, ADR-033 T-2), even
/// when only one installation is reachable, so that cross-machine routing is a durable contract
/// property rather than a retrofit.
/// </summary>
public sealed record JrpTarget
{
    /// <summary>The environment the request is addressed to (ADR-010: environment = installation).</summary>
    public required RuntimeEnvironment Environment { get; init; }

    /// <summary>A short, stable machine identifier.</summary>
    public required string Machine { get; init; }
}
