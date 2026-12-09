namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeDomainAutoTunes operation.
/// </summary>
public sealed record DescribeDomainAutoTunesRequest
{
    /// <summary>
    /// Name of the domain that you want Auto-Tune details about.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// An optional parameter that specifies the maximum number of results to return. You can use nextToken to get the next page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If your initial DescribeDomainAutoTunes operation returns a nextToken, you can include the returned nextToken in subsequent DescribeDomainAutoTunes operations, which returns results in the next page.
    /// </summary>
    public string? NextToken { get; init; }
}
