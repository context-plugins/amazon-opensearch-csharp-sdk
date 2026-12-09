using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeOutboundConnections operation.
/// </summary>
public sealed record DescribeOutboundConnectionsRequest
{
    public OpensearchCcOutboundConnectionSearch202111Request? Body { get; init; }
}
