namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDomainHealth operation.
/// </summary>
public sealed record DescribeDomainHealthRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }
}
