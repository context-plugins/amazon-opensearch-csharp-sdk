using AmazonOpensearch.Models;

namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the AssociatePackage operation.
/// </summary>
public sealed record AssociatePackageRequest
{
    /// <summary>
    /// Internal ID of the package to associate with a domain. Use DescribePackages to find this value.
    /// </summary>
    public required string PackageId { get; init; }

    /// <summary>
    /// Name of the domain to associate the package with.
    /// </summary>
    public required string DomainName { get; init; }

    public PackagesAssociate202111Request? Body { get; init; }
}
