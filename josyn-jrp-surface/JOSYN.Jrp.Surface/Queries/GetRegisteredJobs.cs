using JOSYN.Jrp.Launch;

namespace JOSYN.Jrp.Surface.Queries;

/// <summary>
/// Query: all registered jobs on the target installation, as a lightweight discovery listing.
/// </summary>
public sealed record GetRegisteredJobs
{
    /// <summary>Machine and environment to read from.</summary>
    public required JrpTarget Target { get; init; }
}
