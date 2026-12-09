namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeDomainChangeProgress operation.
/// </summary>
public sealed record DescribeDomainChangeProgressRequest
{
    /// <summary>
    /// The name of the domain to get progress information for.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The specific change ID for which you want to get progress information. If omitted, the request returns information about the most recent configuration change.
    /// </summary>
    public string? Changeid { get; init; }
}
