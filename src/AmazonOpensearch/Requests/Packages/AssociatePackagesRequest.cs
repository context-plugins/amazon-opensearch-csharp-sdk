using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the AssociatePackages operation.
/// </summary>
public sealed record AssociatePackagesRequest
{
    public PackagesAssociateMultiple202111Request? Body { get; init; }
}
