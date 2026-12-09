using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateScheduledAction operation.
/// </summary>
public sealed record UpdateScheduledActionRequest
{
    /// <summary>
    /// The name of the domain to reschedule an action for.
    /// </summary>
    public required string DomainName { get; init; }

    public OpensearchDomainScheduledActionUpdate202111Request? Body { get; init; }
}
