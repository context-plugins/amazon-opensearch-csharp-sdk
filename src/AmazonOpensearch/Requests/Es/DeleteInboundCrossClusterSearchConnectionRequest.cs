namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DeleteInboundCrossClusterSearchConnection operation.
/// </summary>
public sealed record DeleteInboundCrossClusterSearchConnectionRequest
{
    /// <summary>
    /// The id of the inbound connection that you want to permanently delete.
    /// </summary>
    public required string CrossClusterSearchConnectionId { get; init; }
}
