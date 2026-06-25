namespace JOSYN.Jrp.Surface;

/// <summary>
/// The wire-level status of a job session, as reported over JRP.
/// </summary>
/// <remarks>
/// This is a JRP-owned contract enum: it mirrors the platform's internal execution-status
/// state machine value-for-value, but is deliberately decoupled from it so that no backend
/// type crosses the JRP boundary. The read edge (the surface agent) maps the platform's
/// internal status onto this enum; wire clients depend only on this contract and are insulated
/// from backend-internal churn.
/// </remarks>
public enum SessionStatus
{
    /// <summary>The session is being prepared; the job process is starting up and not yet executing.</summary>
    Preparing,

    /// <summary>The job is executing.</summary>
    Running,

    /// <summary>A cancellation has been requested but the job has not yet honoured it.</summary>
    RunningCancellationRequested,

    /// <summary>The job finished and reported a successful result.</summary>
    FinishedSuccessfully,

    /// <summary>The job finished cleanly but reported a domain error in its own subject area.</summary>
    FinishedWithErrors,

    /// <summary>The job terminated because an unhandled error escaped it; it reached no deliberate outcome.</summary>
    FinishedFaulted,

    /// <summary>The job honoured a cancellation request and terminated.</summary>
    FinishedByCancellation,

    /// <summary>The session was rejected during pre-execution negotiation and never ran.</summary>
    FinishedRejected,

    /// <summary>The session ended without reporting any outcome and was reconciled externally.</summary>
    FinishedAbandoned
}
