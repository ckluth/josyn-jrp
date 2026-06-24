using JOSYN.Foundation.ResultPattern;
using JOSYN.Jrp.Launch;

namespace JOSYN.Jrp.Surface;

/// <summary>
/// Produces categorised <see cref="Error"/> values for the JRP surface seam.
/// </summary>
/// <remarks>
/// The platform <see cref="Result"/> carries a single string message. To preserve the named
/// <see cref="JrpErrorCategory"/> taxonomy (ADR-031 DS-2) without fighting the Result pattern,
/// the category is encoded as a <c>[Category]</c> prefix on the message. <see cref="CategoryOf"/>
/// reads it back — the seam point the future <c>HttpAgent</c> uses to map categories onto HTTP
/// status codes. The encoding is an implementation detail of the contract layer, never a wire shape.
/// </remarks>
public static class JrpError
{
    /// <summary>The requested resource does not exist.</summary>
    public static Error NotFound(string detail) => Make(JrpErrorCategory.NotFound, detail);

    /// <summary>The request was malformed or violated a precondition.</summary>
    public static Error Invalid(string detail) => Make(JrpErrorCategory.Invalid, detail);

    /// <summary>An unexpected internal failure occurred while serving the request.</summary>
    public static Error Internal(string detail, Exception? exception = null)
        => Make(JrpErrorCategory.Internal, detail, exception);

    /// <summary>
    /// Recovers the <see cref="JrpErrorCategory"/> from a failed result's message.
    /// Falls back to <see cref="JrpErrorCategory.Internal"/> when no known prefix is present.
    /// </summary>
    public static JrpErrorCategory CategoryOf(string? errorMessage)
    {
        if (string.IsNullOrEmpty(errorMessage) || errorMessage[0] != '[')
            return JrpErrorCategory.Internal;

        var end = errorMessage.IndexOf(']');
        if (end <= 1)
            return JrpErrorCategory.Internal;

        var token = errorMessage[1..end];
        return Enum.TryParse<JrpErrorCategory>(token, out var category)
            ? category
            : JrpErrorCategory.Internal;
    }

    private static Error Make(JrpErrorCategory category, string detail, Exception? exception = null)
        => Result.Error($"[{category}] {detail}", exception);
}
