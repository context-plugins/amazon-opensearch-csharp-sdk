using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the DissociatePackages operation.
/// </summary>
public sealed record DissociatePackagesRequest
{
    public PackagesDissociateMultiple202111Request? Body { get; init; }
}
