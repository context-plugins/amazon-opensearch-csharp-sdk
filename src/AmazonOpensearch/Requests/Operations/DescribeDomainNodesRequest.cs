namespace AmazonOpensearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDomainNodes operation.
/// </summary>
public sealed record DescribeDomainNodesRequest
{
    /// <summary>
    /// The name of the domain.
    /// </summary>
    public required string DomainName { get; init; }
}
