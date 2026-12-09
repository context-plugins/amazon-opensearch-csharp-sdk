using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the UpdatePackageScope operation.
/// </summary>
public sealed record UpdatePackageScopeRequest
{
    public PackagesUpdateScope202111Request? Body { get; init; }
}
