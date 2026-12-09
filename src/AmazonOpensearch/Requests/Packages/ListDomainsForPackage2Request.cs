namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the ListDomainsForPackage2 operation.
/// </summary>
public sealed record ListDomainsForPackage2Request
{
    /// <summary>
    /// The unique identifier of the package for which to list associated domains.
    /// </summary>
    public required string PackageId { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListDomainsForPackage operation returns a nextToken, you can include the returned nextToken in subsequent ListDomainsForPackage operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
