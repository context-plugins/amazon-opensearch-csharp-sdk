namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DescribeElasticsearchDomain operation.
/// </summary>
public sealed record DescribeElasticsearchDomainRequest
{
    /// <summary>
    /// The name of the Elasticsearch domain for which you want information.
    /// </summary>
    public required string DomainName { get; init; }
}
