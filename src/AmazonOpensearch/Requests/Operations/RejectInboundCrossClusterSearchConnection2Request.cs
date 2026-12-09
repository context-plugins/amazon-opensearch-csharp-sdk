namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the RejectInboundCrossClusterSearchConnection2 operation.
/// </summary>
public sealed record RejectInboundCrossClusterSearchConnection2Request
{
    /// <summary>
    /// The id of the inbound connection that you want to reject.
    /// </summary>
    public required string CrossClusterSearchConnectionId { get; init; }
}
