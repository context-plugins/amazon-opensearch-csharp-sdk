namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the RejectInboundConnection operation.
/// </summary>
public sealed record RejectInboundConnectionRequest
{
    /// <summary>
    /// The unique identifier of the inbound connection to reject.
    /// </summary>
    public required string ConnectionId { get; init; }
}
