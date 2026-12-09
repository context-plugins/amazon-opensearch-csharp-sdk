namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the AssociatePackageAmazonOpenSearchServicePackagesApi operation.
/// </summary>
public sealed record AssociatePackageAmazonOpenSearchServicePackagesApiRequest
{
    /// <summary>
    /// Internal ID of the package that you want to associate with a domain. Use DescribePackages to find this value.
    /// </summary>
    public required string PackageId { get; init; }

    /// <summary>
    /// Name of the domain that you want to associate the package with.
    /// </summary>
    public required string DomainName { get; init; }
}
