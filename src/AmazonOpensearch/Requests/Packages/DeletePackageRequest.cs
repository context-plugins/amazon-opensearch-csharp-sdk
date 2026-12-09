namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the DeletePackage operation.
/// </summary>
public sealed record DeletePackageRequest
{
    /// <summary>
    /// The internal ID of the package you want to delete. Use DescribePackages to find this value.
    /// </summary>
    public required string PackageId { get; init; }
}
