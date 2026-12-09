namespace AmazonOpensearch.Requests.Packages;

/// <summary>
/// The inputs of the ListPackagesForDomain12 operation.
/// </summary>
public sealed record ListPackagesForDomain12Request
{
    /// <summary>
    /// The name of the domain for which you want to list associated packages.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// Limits results to a maximum number of packages.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Used for pagination. Only necessary if a previous API call includes a non-null NextToken value. If provided, returns results for the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
