using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the CreateVpcEndpoint2 operation.
/// </summary>
public sealed record CreateVpcEndpoint2Request
{
    public OpensearchVpcEndpoints202111Request? Body { get; init; }
}
