namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the RejectInboundCrossClusterSearchConnection operation.
/// </summary>
public sealed record RejectInboundCrossClusterSearchConnectionRequest
{
    /// <summary>
    /// The id of the inbound connection that you want to reject.
    /// </summary>
    public required string CrossClusterSearchConnectionId { get; init; }
}
