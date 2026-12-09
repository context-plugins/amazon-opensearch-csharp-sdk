using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the DescribePackages operation.
/// </summary>
public sealed record DescribePackagesRequest
{
    public PackagesDescribe202111Request? Body { get; init; }
}
