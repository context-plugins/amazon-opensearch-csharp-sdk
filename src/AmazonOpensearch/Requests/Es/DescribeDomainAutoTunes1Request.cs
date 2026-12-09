namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeDomainAutoTunes1 operation.
/// </summary>
public sealed record DescribeDomainAutoTunes1Request
{
    /// <summary>
    /// Specifies the domain name for which you want Auto-Tune action details.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// Set this value to limit the number of results returned. If not specified, defaults to 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// NextToken is sent in case the earlier API call results contain the NextToken. It is used for pagination.
    /// </summary>
    public string? NextToken { get; init; }
}
