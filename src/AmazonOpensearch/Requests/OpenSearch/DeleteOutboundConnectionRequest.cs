namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DeleteOutboundConnection operation.
/// </summary>
public sealed record DeleteOutboundConnectionRequest
{
    /// <summary>
    /// The ID of the outbound connection you want to permanently delete.
    /// </summary>
    public required string ConnectionId { get; init; }
}
