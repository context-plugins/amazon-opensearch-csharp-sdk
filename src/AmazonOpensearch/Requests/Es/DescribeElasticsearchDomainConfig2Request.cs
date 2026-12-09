namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeElasticsearchDomainConfig2 operation.
/// </summary>
public sealed record DescribeElasticsearchDomainConfig2Request
{
    /// <summary>
    /// The Elasticsearch domain that you want to get information about.
    /// </summary>
    public required string DomainName { get; init; }
}
