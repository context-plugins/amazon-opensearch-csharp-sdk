namespace AmazonOpensearch.Requests.OpenSearch;

/// <summary>
/// The inputs of the DescribeDomain operation.
/// </summary>
public sealed record DescribeDomainRequest
{
    /// <summary>
    /// The name of the domain that you want information about.
    /// </summary>
    public required string DomainName { get; init; }
}
