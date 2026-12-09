namespace AmazonOpensearch.Requests.Config;

/// <summary>
/// The inputs of the DescribeDomainConfig operation.
/// </summary>
public sealed record DescribeDomainConfigRequest
{
    /// <summary>
    /// Name of the OpenSearch Service domain configuration that you want to describe.
    /// </summary>
    public required string DomainName { get; init; }
}
