using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeInboundCrossClusterSearchConnections operation.
/// </summary>
public sealed record DescribeInboundCrossClusterSearchConnectionsRequest
{
    public EsCcsInboundConnectionSearch201511Request? Body { get; init; }
}
