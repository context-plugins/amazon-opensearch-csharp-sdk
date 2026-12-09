namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the ListDomainsForPackage12 operation.
/// </summary>
public sealed record ListDomainsForPackage12Request
{
    /// <summary>
    /// The package for which to list domains.
    /// </summary>
    public required string PackageId { get; init; }

    /// <summary>
    /// Limits results to a maximum number of domains.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Used for pagination. Only necessary if a previous API call includes a non-null NextToken value. If provided, returns results for the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
