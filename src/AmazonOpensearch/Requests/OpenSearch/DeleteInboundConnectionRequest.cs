namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DeleteInboundConnection operation.
/// </summary>
public sealed record DeleteInboundConnectionRequest
{
    /// <summary>
    /// The ID of the inbound connection to permanently delete.
    /// </summary>
    public required string ConnectionId { get; init; }
}
