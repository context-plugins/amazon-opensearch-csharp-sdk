using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the CreateOutboundCrossClusterSearchConnection operation.
/// </summary>
public sealed record CreateOutboundCrossClusterSearchConnectionRequest
{
    public EsCcsOutboundConnection201511Request? Body { get; init; }
}
