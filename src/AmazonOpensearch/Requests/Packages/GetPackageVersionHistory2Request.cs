namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the GetPackageVersionHistory2 operation.
/// </summary>
public sealed record GetPackageVersionHistory2Request
{
    /// <summary>
    /// The unique identifier of the package.
    /// </summary>
    public required string PackageId { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial GetPackageVersionHistory operation returns a nextToken, you can include the returned nextToken in subsequent GetPackageVersionHistory operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
