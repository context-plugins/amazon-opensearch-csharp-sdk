using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the UpdateVpcEndpoint2 operation.
/// </summary>
public sealed record UpdateVpcEndpoint2Request
{
    public OpensearchVpcEndpointsUpdate202111Request? Body { get; init; }
}
