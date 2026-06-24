using JOSYN.Jrp.Launch;

namespace JOSYN.Jrp.Surface.Queries;

/// <summary>
/// Query: all argument records for one registered job on the target installation.
/// </summary>
/// <remarks>
/// Returns <see cref="JrpErrorCategory.NotFound"/> when no job with the given name is registered
/// on the target.
/// </remarks>
public sealed record GetJobArguments
{
    /// <summary>Machine and environment to read from.</summary>
    public required JrpTarget Target { get; init; }

    /// <summary>Registry name of the job whose arguments are requested.</summary>
    public required string JobName { get; init; }
}
