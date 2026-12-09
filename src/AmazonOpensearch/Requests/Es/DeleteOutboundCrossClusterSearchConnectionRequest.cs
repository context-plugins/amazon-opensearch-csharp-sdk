namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DeleteOutboundCrossClusterSearchConnection operation.
/// </summary>
public sealed record DeleteOutboundCrossClusterSearchConnectionRequest
{
    /// <summary>
    /// The id of the outbound connection that you want to permanently delete.
    /// </summary>
    public required string CrossClusterSearchConnectionId { get; init; }
}
