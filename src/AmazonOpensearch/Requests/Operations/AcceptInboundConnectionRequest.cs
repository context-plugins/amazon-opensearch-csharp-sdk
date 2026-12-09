namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the AcceptInboundConnection operation.
/// </summary>
public sealed record AcceptInboundConnectionRequest
{
    /// <summary>
    /// The ID of the inbound connection to accept.
    /// </summary>
    public required string ConnectionId { get; init; }
}
