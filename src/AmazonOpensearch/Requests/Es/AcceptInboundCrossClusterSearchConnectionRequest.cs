namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the AcceptInboundCrossClusterSearchConnection operation.
/// </summary>
public sealed record AcceptInboundCrossClusterSearchConnectionRequest
{
    /// <summary>
    /// The id of the inbound connection that you want to accept.
    /// </summary>
    public required string CrossClusterSearchConnectionId { get; init; }
}
