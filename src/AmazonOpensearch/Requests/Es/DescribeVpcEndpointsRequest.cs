using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeVpcEndpoints operation.
/// </summary>
public sealed record DescribeVpcEndpointsRequest
{
    public EsVpcEndpointsDescribe201511Request? Body { get; init; }
}
