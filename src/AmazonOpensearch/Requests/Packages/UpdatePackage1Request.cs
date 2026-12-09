using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the UpdatePackage1 operation.
/// </summary>
public sealed record UpdatePackage1Request
{
    public PackagesUpdate201511Request? Body { get; init; }
}
