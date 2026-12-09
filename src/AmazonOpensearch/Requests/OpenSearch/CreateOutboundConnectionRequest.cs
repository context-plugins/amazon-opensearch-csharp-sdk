using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the CreateOutboundConnection operation.
/// </summary>
public sealed record CreateOutboundConnectionRequest
{
    public OpensearchCcOutboundConnection202111Request? Body { get; init; }
}
