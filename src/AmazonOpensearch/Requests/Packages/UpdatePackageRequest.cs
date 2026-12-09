using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the UpdatePackage operation.
/// </summary>
public sealed record UpdatePackageRequest
{
    public PackagesUpdate202111Request? Body { get; init; }
}
