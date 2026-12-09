using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeOutboundCrossClusterSearchConnections operation.
/// </summary>
public sealed record DescribeOutboundCrossClusterSearchConnectionsRequest
{
    public EsCcsOutboundConnectionSearch201511Request? Body { get; init; }
}
