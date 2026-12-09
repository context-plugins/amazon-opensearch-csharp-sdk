namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeDomainChangeProgress1 operation.
/// </summary>
public sealed record DescribeDomainChangeProgress1Request
{
    /// <summary>
    /// The domain you want to get the progress information about.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The specific change ID for which you want to get progress information. This is an optional parameter. If omitted, the service returns information about the most recent configuration change.
    /// </summary>
    public string? Changeid { get; init; }
}
