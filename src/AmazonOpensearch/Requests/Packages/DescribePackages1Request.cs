using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the DescribePackages1 operation.
/// </summary>
public sealed record DescribePackages1Request
{
    public PackagesDescribe201511Request? Body { get; init; }
}
