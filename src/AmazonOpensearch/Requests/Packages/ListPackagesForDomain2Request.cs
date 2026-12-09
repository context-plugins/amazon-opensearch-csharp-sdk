namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the ListPackagesForDomain2 operation.
/// </summary>
public sealed record ListPackagesForDomain2Request
{
    /// <summary>
    /// The name of the domain for which you want to list associated packages.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial ListPackagesForDomain operation returns a nextToken, you can include the returned nextToken in subsequent ListPackagesForDomain operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
