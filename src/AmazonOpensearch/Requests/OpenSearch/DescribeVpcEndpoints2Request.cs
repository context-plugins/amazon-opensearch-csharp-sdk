using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeVpcEndpoints2 operation.
/// </summary>
public sealed record DescribeVpcEndpoints2Request
{
    public OpensearchVpcEndpointsDescribe202111Request? Body { get; init; }
}
