namespace AmazonOpensearch.Requests.Config;

/// <summary>
/// The inputs of the DescribeElasticsearchDomainConfig operation.
/// </summary>
public sealed record DescribeElasticsearchDomainConfigRequest
{
    /// <summary>
    /// The Elasticsearch domain that you want to get information about.
    /// </summary>
    public required string DomainName { get; init; }
}
