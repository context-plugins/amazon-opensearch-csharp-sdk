namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the DeletePackage1 operation.
/// </summary>
public sealed record DeletePackage1Request
{
    /// <summary>
    /// Internal ID of the package that you want to delete. Use DescribePackages to find this value.
    /// </summary>
    public required string PackageId { get; init; }
}
