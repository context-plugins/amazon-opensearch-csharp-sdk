namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the AcceptInboundCrossClusterSearchConnection2 operation.
/// </summary>
public sealed record AcceptInboundCrossClusterSearchConnection2Request
{
    /// <summary>
    /// The id of the inbound connection that you want to accept.
    /// </summary>
    public required string CrossClusterSearchConnectionId { get; init; }
}
