namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the GetPackageVersionHistory12 operation.
/// </summary>
public sealed record GetPackageVersionHistory12Request
{
    /// <summary>
    /// Returns an audit history of versions of the package.
    /// </summary>
    public required string PackageId { get; init; }

    /// <summary>
    /// Limits results to a maximum number of versions.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Used for pagination. Only necessary if a previous API call includes a non-null NextToken value. If provided, returns results for the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
