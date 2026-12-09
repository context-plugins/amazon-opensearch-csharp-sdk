using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeInboundConnections operation.
/// </summary>
public sealed record DescribeInboundConnectionsRequest
{
    public OpensearchCcInboundConnectionSearch202111Request? Body { get; init; }
}
