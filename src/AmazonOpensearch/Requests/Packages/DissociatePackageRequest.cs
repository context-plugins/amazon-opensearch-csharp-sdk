namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the DissociatePackage operation.
/// </summary>
public sealed record DissociatePackageRequest
{
    /// <summary>
    /// Internal ID of the package to dissociate from the domain. Use ListPackagesForDomain to find this value.
    /// </summary>
    public required string PackageId { get; init; }

    /// <summary>
    /// Name of the domain to dissociate the package from.
    /// </summary>
    public required string DomainName { get; init; }
}
