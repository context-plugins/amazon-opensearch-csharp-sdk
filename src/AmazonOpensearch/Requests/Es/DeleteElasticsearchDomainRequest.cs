namespace AmazonOpensearch.Requests.Es;

/// <summary>
/// The inputs of the DeleteElasticsearchDomain operation.
/// </summary>
public sealed record DeleteElasticsearchDomainRequest
{
    /// <summary>
    /// The name of the Elasticsearch domain that you want to permanently delete.
    /// </summary>
    public required string DomainName { get; init; }
}
